// Entry point. Keep this file minimal: the menu and logic will live in their own classes.
using TaskTracker.Interfaces;
using TaskTracker.Logging;

Console.WriteLine("Task & Project Tracker");
FileLogger.Instance.Info("Application started");
Console.WriteLine($"Log file: {FileLogger.Instance.LogFilePath}");
