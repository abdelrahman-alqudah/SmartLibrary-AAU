namespace SmartLibrary.Models;

/// <summary>
/// Supported academic catalog categories displayed in the TreeView and analytics chart.
/// </summary>
public enum BookCategory
{
    ComputerScience,
    Engineering,
    Mathematics,
    Literature,
    History,
    Science
}

/// <summary>
/// Operational availability status of a catalog title.
/// </summary>
public enum BookStatus
{
    Available,
    LowStock,
    CheckedOut,
    ReferenceOnly
}

/// <summary>
/// Membership tiers governing loan duration, borrowing cap, and daily late fine rates.
/// </summary>
public enum MemberType
{
    Student,
    Faculty,
    Staff
}

/// <summary>
/// Lifecycle status of a borrowing transaction.
/// </summary>
public enum LoanStatus
{
    Borrowed,
    Overdue,
    Returned
}

