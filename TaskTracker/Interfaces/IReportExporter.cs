using TaskTracker.Reports;

namespace TaskTracker.Interfaces;

/// <summary>Writes a <see cref="TaskReport"/> to a file in some format (CSV, TXT, ...).</summary>
public interface IReportExporter
{
    string FormatName { get; }

    /// <summary>File extension without the dot, e.g. "csv".</summary>
    string FileExtension { get; }

    void Export(TaskReport report, string filePath);
}
