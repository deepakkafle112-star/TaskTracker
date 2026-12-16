using System.Globalization;
using System.Text;
using TaskTracker.Interfaces;
using TaskTracker.Models;

namespace TaskTracker.Reports;

/// <summary>Writes overdue and upcoming tasks as CSV, which opens in Excel.</summary>
public sealed class CsvReportExporter : IReportExporter
{
    public string FormatName => "CSV";
    public string FileExtension => "csv";

    public void Export(TaskReport report, string filePath)
    {
        ArgumentNullException.ThrowIfNull(report);

        var csv = new StringBuilder();
        csv.AppendLine("Section,Id,Type,Title,Assignee,Priority,Status,DueDate,DaysFromToday,Details");
        foreach (TaskItem task in report.Overdue)
            AppendRow(csv, "Overdue", task, report.ReportDate);
        foreach (TaskItem task in report.Upcoming)
            AppendRow(csv, "Upcoming", task, report.ReportDate);

        File.WriteAllText(filePath, csv.ToString(), Encoding.UTF8);
    }

    /// <summary>Quotes a value if it contains a comma, quote or line break (RFC 4180).</summary>
    public static string Escape(string value)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;
        if (value.IndexOfAny(new[] { ',', '"', '\n', '\r' }) < 0)
            return value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    private static void AppendRow(StringBuilder csv, string section, TaskItem task, DateTime today)
    {
        string[] fields =
        {
            section,
            task.Id,
            task.TypeLabel,
            task.Title,
            task.Assignee,
            task.Priority.ToString(),
            task.Status.ToDisplayString(),
            task.DueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            task.DaysUntilDue(today).ToString(CultureInfo.InvariantCulture),
            task.GetExtraDetails()
        };
        csv.AppendLine(string.Join(",", fields.Select(Escape)));
    }
}
