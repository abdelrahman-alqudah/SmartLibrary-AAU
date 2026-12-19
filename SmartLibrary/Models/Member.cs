namespace SmartLibrary.Models;

/// <summary>
/// Represents a registered university library member.
/// </summary>
public sealed class Member
{
    public int MemberID { get; set; }
    public string UniversityID { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public MemberType MemberType { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime JoinedDate { get; set; } = DateTime.Today;

    public string DisplayLabel => $"{FullName} ({UniversityID} | {MemberType})";
}

