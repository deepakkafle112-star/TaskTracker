using System.Text;
using TaskTracker.Models;
using TaskTracker.Interfaces;

namespace TaskTracker.Reports;

/// <summary>Writes a human-readable report with a status summary.</summary>
public sealed class TextReportExporter : IReportExporter
{
    public string FormatName => "Text";
    public string FileExtension => "txt";

    public void Export(TaskReport report, string filePath)
    {
        ArgumentNullException.ThrowIfNull(report);

        var text = new StringBuilder();
        text.AppendLine("TASK & PROJECT TRACKER - STATUS REPORT");
        text.AppendLine(new string('=', 60));
        text.AppendLine($"Generated:     {report.GeneratedAt:yyyy-MM-dd HH:mm}");
        text.AppendLine($"Total tasks:   {report.TotalTasks}");
        foreach (var (status, count) in report.StatusCounts)
            text.AppendLine($"  {status.ToDisplayString(),-12} {count}");
        text.AppendLine();

        AppendSection(text, $"OVERDUE ({report.Overdue.Count})", report.Overdue, report.ReportDate);
        AppendSection(text, $"DUE IN THE NEXT {report.UpcomingDays} DAY(S) ({report.Upcoming.Count})",
                      report.Upcoming, report.ReportDate);

        File.WriteAllText(filePath, text.ToString(), Encoding.UTF8);
    }

    private static void AppendSection(StringBuilder text, string heading, IReadOnlyList<TaskItem> tasks, DateTime today)
    {
        text.AppendLine(heading);
        text.AppendLine(new string('-', 60));
        if (tasks.Count == 0)
            text.AppendLine("  (none)");

        foreach (TaskItem task in tasks)
        {
            int days = task.DaysUntilDue(today);
            string when = days < 0 ? $"{-days} day(s) late" : days == 0 ? "due today" : $"in {days} day(s)";
            text.AppendLine($"  {task.Id}  {task.DueDate:yyyy-MM-dd} ({when})  [{task.Priority}] {task.Title} - {task.Assignee}");
        }
        text.AppendLine();
    }
}
