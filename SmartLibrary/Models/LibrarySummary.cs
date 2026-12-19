namespace SmartLibrary.Models;

/// <summary>
/// Aggregated KPI metrics displayed on the main dashboard and analytics chart.
/// </summary>
public sealed class LibrarySummary
{
    public int TotalBooks { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
    public int TotalMembers { get; set; }
    public int ActiveLoans { get; set; }
    public int OverdueLoans { get; set; }
    public int ReturnedLoans { get; set; }
    public decimal TotalFinesCollected { get; set; }
    public int AvailabilityPercent { get; set; }
    public Dictionary<BookCategory, int> CategoryCounts { get; } = new();
}

