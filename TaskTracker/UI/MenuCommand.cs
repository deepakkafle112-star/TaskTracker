namespace TaskTracker.UI;

/// <summary>
/// One menu entry: the key the user types, the label, and the action to run.
/// The menu is a list of these (a simple Command pattern), so adding an
/// option means adding one line instead of another case in a big switch.
/// </summary>
public sealed record MenuCommand(string Key, string Label, Action Execute, bool PauseAfter = true);
