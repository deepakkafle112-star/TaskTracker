using System.Text.Json;
using System.Text.Json.Serialization;
using TaskTracker.Exceptions;
using TaskTracker.Interfaces;

namespace TaskTracker.Persistence;

/// <summary>
/// Saves and loads a list of items as JSON.
/// Error handling:
///  - missing file           -> normal on first run: info logged, empty list returned
///                              (the file is created on the first save).
///  - empty file             -> warning logged, empty list returned.
///  - malformed JSON         -> the bad file is copied to "*.corrupt-&lt;time&gt;.json" so
///                              nothing is lost, an error is logged, empty list returned.
///  - disk/permission errors -> wrapped in a DataStoreException for the UI to show.
/// Saving writes to a temporary file first and then replaces the real file,
/// so a crash half-way through a save cannot corrupt the existing data.
/// </summary>
public sealed class JsonFileDataStore<T> : IDataStore<T>
{
    public static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _filePath;
    private readonly IAppLogger _logger;

    public JsonFileDataStore(string filePath, IAppLogger logger)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("A file path is required.", nameof(filePath));

        _filePath = filePath;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public string Location => _filePath;

    /// <summary>Set after Load() if a corrupt file was moved aside; null otherwise.</summary>
    public string? LastCorruptBackupPath { get; private set; }

    public string? LastLoadProblem { get; private set; }

    public IReadOnlyList<T> Load()
    {
        LastCorruptBackupPath = null;
        LastLoadProblem = null;

        if (!File.Exists(_filePath))
        {
            // Not an error: this is the first run. The file is created on the first save.
            _logger.Info($"Data file '{_filePath}' not found (first run). It will be created when the first task is saved.");
            return Array.Empty<T>();
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                _logger.Warning($"Data file '{_filePath}' is empty. Starting with an empty list.");
                return Array.Empty<T>();
            }

            List<T>? items = JsonSerializer.Deserialize<List<T>>(json, SerializerOptions);
            if (items is null)
            {
                _logger.Warning($"Data file '{_filePath}' contained 'null'. Starting with an empty list.");
                return Array.Empty<T>();
            }

            // A JSON array such as [ {...}, null ] gives null entries: drop them.
            return items.Where(item => item is not null).ToList();
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            // NotSupportedException: e.g. a task with a missing or unknown "taskType".
            LastCorruptBackupPath = BackUpCorruptFile();
            LastLoadProblem = $"The data file was damaged and could not be read. A copy was kept at {LastCorruptBackupPath}.";
            _logger.Error($"Data file '{_filePath}' is malformed ({ex.Message}). " +
                          $"A copy was saved to '{LastCorruptBackupPath}'. Starting with an empty list.");
            return Array.Empty<T>();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.Error($"Could not read data file '{_filePath}': {ex.Message}");
            throw new DataStoreException($"Could not read the data file: {ex.Message}", ex);
        }
    }

    public void Save(IEnumerable<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        string tempPath = _filePath + ".tmp";

        try
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            string json = JsonSerializer.Serialize(items.ToList(), SerializerOptions);
            File.WriteAllText(tempPath, json);
            File.Move(tempPath, _filePath, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.Error($"Could not save data file '{_filePath}': {ex.Message}");
            throw new DataStoreException($"Could not save the data file: {ex.Message}", ex);
        }
    }

    private string BackUpCorruptFile()
    {
        string backupPath = Path.ChangeExtension(_filePath, null)
                            + $".corrupt-{DateTime.Now:yyyyMMdd-HHmmss}.json";
        try
        {
            File.Copy(_filePath, backupPath, overwrite: true);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.Error($"Could not back up corrupt file: {ex.Message}");
        }
        return backupPath;
    }
}
