using TaskTracker.Models;

namespace TaskTracker.Reports;

/// <summary>A snapshot of overdue and upcoming work, ready to export.</summary>
public sealed record TaskReport(
    DateTime GeneratedAt,
    DateTime ReportDate,
    int UpcomingDays,
    int TotalTasks,
    IReadOnlyList<TaskItem> Overdue,
    IReadOnlyList<TaskItem> Upcoming,
    IReadOnlyDictionary<WorkStatus, int> StatusCounts);
