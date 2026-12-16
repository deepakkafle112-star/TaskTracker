using System.Globalization;

namespace TaskTracker.UI;

/// <summary>Thrown when the input stream ends (e.g. Ctrl+Z / Ctrl+D), so the app can exit cleanly.</summary>
public sealed class EndOfInputException : Exception
{
    public EndOfInputException() : base("Input ended.") { }
}

/// <summary>
/// Reads and validates keyboard input. Every method keeps asking until the
/// value is valid, so the rest of the app never sees bad input.
/// </summary>
public static class ConsoleInput
{
    private static readonly string[] DateFormats = { "yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy" };

    public static string ReadLine()
    {
        string? line = Console.ReadLine();
        if (line is null)
            throw new EndOfInputException();
        return line.Trim();
    }

    public static string ReadRequired(string prompt, int maxLength = int.MaxValue)
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string value = ReadLine();
            if (value.Length == 0)
                ConsoleUi.Error("This field is required.");
            else if (value.Length > maxLength)
                ConsoleUi.Error($"Please enter no more than {maxLength} characters.");
            else
                return value;
        }
    }

    /// <summary>Returns null if the user just presses Enter (used for "keep current value").</summary>
    public static string? ReadOptional(string prompt)
    {
        Console.Write($"{prompt}: ");
        string value = ReadLine();
        return value.Length == 0 ? null : value;
    }

    public static int ReadInt(string prompt, int min, int max, int? defaultValue = null)
    {
        while (true)
        {
            string hint = defaultValue is null ? $"{min}-{max}" : $"{min}-{max}, Enter = {defaultValue}";
            Console.Write($"{prompt} ({hint}): ");
            string value = ReadLine();

            if (value.Length == 0 && defaultValue is not null)
                return defaultValue.Value;
            if (int.TryParse(value, out int number) && number >= min && number <= max)
                return number;

            ConsoleUi.Error($"Please enter a whole number from {min} to {max}.");
        }
    }

    /// <summary>Accepts yyyy-MM-dd, dd/MM/yyyy, or +N for "N days from today".</summary>
    public static DateTime ReadDate(string prompt, DateTime today)
    {
        while (true)
        {
            Console.Write($"{prompt} (yyyy-MM-dd, or +N days): ");
            if (TryParseDate(ReadLine(), today, out DateTime date))
                return date;
            ConsoleUi.Error("That is not a valid date. Example: 2026-12-31 or +7");
        }
    }

    public static DateTime? ReadOptionalDate(string prompt, DateTime today)
    {
        while (true)
        {
            Console.Write($"{prompt} (yyyy-MM-dd or +N, Enter = keep): ");
            string value = ReadLine();
            if (value.Length == 0)
                return null;
            if (TryParseDate(value, today, out DateTime date))
                return date;
            ConsoleUi.Error("That is not a valid date. Example: 2026-12-31 or +7");
        }
    }

    public static TEnum ReadEnum<TEnum>(string prompt, Func<TEnum, string>? display = null) where TEnum : struct, Enum =>
        ReadEnumCore<TEnum>(prompt, allowEmpty: false, display) ?? throw new InvalidOperationException();

    /// <summary>Returns null if the user presses Enter.</summary>
    public static TEnum? ReadOptionalEnum<TEnum>(string prompt, Func<TEnum, string>? display = null) where TEnum : struct, Enum =>
        ReadEnumCore<TEnum>(prompt, allowEmpty: true, display);

    public static bool Confirm(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (y/n): ");
            string value = ReadLine().ToLowerInvariant();
            if (value is "y" or "yes") return true;
            if (value is "n" or "no") return false;
            ConsoleUi.Error("Please answer y or n.");
        }
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.Write("Press Enter to return to the menu...");
        ReadLine();
    }

    private static TEnum? ReadEnumCore<TEnum>(string prompt, bool allowEmpty, Func<TEnum, string>? display)
        where TEnum : struct, Enum
    {
        TEnum[] values = Enum.GetValues<TEnum>();
        display ??= v => v.ToString();

        Console.WriteLine($"{prompt}:");
        for (int i = 0; i < values.Length; i++)
            Console.WriteLine($"  {i + 1}. {display(values[i])}");

        while (true)
        {
            Console.Write(allowEmpty ? "Choose a number (Enter = keep): " : "Choose a number: ");
            string value = ReadLine();
            if (value.Length == 0 && allowEmpty)
                return null;
            if (int.TryParse(value, out int choice) && choice >= 1 && choice <= values.Length)
                return values[choice - 1];
            ConsoleUi.Error($"Please enter a number from 1 to {values.Length}.");
        }
    }

    private static bool TryParseDate(string value, DateTime today, out DateTime date)
    {
        if (value.StartsWith('+') && int.TryParse(value.AsSpan(1), out int days) && days is >= 0 and <= 3650)
        {
            date = today.Date.AddDays(days);
            return true;
        }
        return DateTime.TryParseExact(value, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
    }
}
