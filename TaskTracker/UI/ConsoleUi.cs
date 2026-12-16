using TaskTracker.Models;

namespace TaskTracker.UI;

/// <summary>Output helpers: headings, coloured messages and the task table.</summary>
public static class ConsoleUi
{
    public static void Heading(string text)
    {
        Console.WriteLine();
        WriteColoured(ConsoleColor.Cyan, $"=== {text} ===");
    }

    public static void Success(string message) => WriteColoured(ConsoleColor.Green, message);
    public static void Warning(string message) => WriteColoured(ConsoleColor.Yellow, message);
    public static void Error(string message) => WriteColoured(ConsoleColor.Red, message);

    /// <summary>Prints tasks as a table. Overdue tasks are red, finished ones grey.</summary>
    public static void PrintTaskTable(IReadOnlyList<TaskItem> tasks, DateTime today)
    {
        if (tasks.Count == 0)
        {
            Warning("No tasks to show.");
            return;
        }

        string header = $"{"ID",-9}{"Type",-9}{"Title",-32}{"Priority",-10}{"Status",-13}{"Due",-12}{"Assignee",-12}";
        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length));

        foreach (TaskItem task in tasks)
        {
            string due = task.DueDate.ToString("yyyy-MM-dd") + (task.IsOverdue(today) ? "!" : "");
            string row = $"{task.Id,-9}{task.TypeLabel,-9}{Truncate(task.Title, 30),-32}{task.Priority,-10}" +
                         $"{task.Status.ToDisplayString(),-13}{due,-12}{Truncate(task.Assignee, 12),-12}";

            if (task.IsOverdue(today))
                WriteColoured(ConsoleColor.Red, row);
            else if (task.Status == WorkStatus.Done)
                WriteColoured(ConsoleColor.DarkGray, row);
            else
                Console.WriteLine(row);
        }
        Console.WriteLine($"{tasks.Count} task(s). '!' = overdue.");
    }

    public static void PrintTaskDetails(TaskItem task, DateTime today)
    {
        Console.WriteLine($"  ID:          {task.Id}");
        Console.WriteLine($"  Type:        {task.TypeLabel} ({task.GetExtraDetails()})");
        Console.WriteLine($"  Title:       {task.Title}");
        Console.WriteLine($"  Description: {(task.Description.Length == 0 ? "-" : task.Description)}");
        Console.WriteLine($"  Priority:    {task.Priority}");
        Console.WriteLine($"  Status:      {task.Status.ToDisplayString()}");
        Console.WriteLine($"  Due:         {task.DueDate:yyyy-MM-dd}{(task.IsOverdue(today) ? "  (OVERDUE)" : "")}");
        Console.WriteLine($"  Assignee:    {task.Assignee}");
        Console.WriteLine($"  Created:     {task.CreatedAt:yyyy-MM-dd HH:mm}");
        if (task.CompletedAt is not null)
            Console.WriteLine($"  Completed:   {task.CompletedAt:yyyy-MM-dd HH:mm}");
        Console.WriteLine($"  Urgency:     {task.CalculateUrgency(today)}");
    }

    private static string Truncate(string text, int max) =>
        text.Length <= max ? text : text[..(max - 3)] + "...";

    private static void WriteColoured(ConsoleColor colour, string text)
    {
        ConsoleColor previous = Console.ForegroundColor;
        Console.ForegroundColor = colour;
        Console.WriteLine(text);
        Console.ForegroundColor = previous;
    }
}
