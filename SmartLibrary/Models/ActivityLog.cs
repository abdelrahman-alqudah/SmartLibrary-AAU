namespace SmartLibrary.Models;

/// <summary>
/// Represents an auditable library activity log entry.
/// </summary>
public sealed class ActivityLog
{
    public int LogID { get; set; }
    public string ActionType { get; set; } = "INFO";
    public string Details { get; set; } = string.Empty;
    public DateTime LoggedAt { get; set; } = DateTime.Now;
}

