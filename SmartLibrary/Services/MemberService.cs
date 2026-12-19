using SmartLibrary.Data;
using SmartLibrary.Models;

namespace SmartLibrary.Services;

/// <summary>
/// Manages library member accounts, tier policy summaries (switch-case), and deletion safety checks.
/// </summary>
public sealed class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepo;
    private readonly IBorrowRepository _borrowRepo;
    private readonly IActivityLogRepository _logRepo;
    private readonly ILibraryValidationService _validation;

    public MemberService(
        IMemberRepository memberRepo,
        IBorrowRepository borrowRepo,
        IActivityLogRepository logRepo,
        ILibraryValidationService validation)
    {
        _memberRepo = memberRepo;
        _borrowRepo = borrowRepo;
        _logRepo = logRepo;
        _validation = validation;
    }

    public List<Member> GetAllMembers() => _memberRepo.GetAll();

    public List<Member> SearchMembers(string? query, MemberType? typeFilter, bool activeOnly = false) =>
        _memberRepo.Search(query, typeFilter, activeOnly);

    public Member? GetMemberById(int memberId) => _memberRepo.GetById(memberId);

    public int GetActiveLoanCount(int memberId) => _borrowRepo.CountActiveLoansByMember(memberId);

    public string GetTierPolicySummary(MemberType type)
    {
        switch (type)
        {
            case MemberType.Faculty:
                return "FACULTY TIER: Max 6 active books | 30-day loan period | 0.25 JOD/day late fine";
            case MemberType.Staff:
                return "STAFF TIER: Max 4 active books | 21-day loan period | 0.35 JOD/day late fine";
            case MemberType.Student:
            default:
                return "STUDENT TIER: Max 3 active books | 14-day loan period | 0.50 JOD/day late fine";
        }
    }

    public (bool Success, string Message) AddMember(Member member)
    {
        ValidationResult validation = _validation.ValidateMemberInput(member, editingMemberId: null);
        if (!validation.IsValid)
        {
            return (false, validation.ErrorMessage);
        }

        member.UniversityID = member.UniversityID.Trim().ToUpperInvariant();
        member.FullName = member.FullName.Trim();
        member.Email = member.Email.Trim();
        member.Phone = member.Phone.Trim();
        member.JoinedDate = DateTime.Today;

        _memberRepo.Insert(member);
        _logRepo.Insert(new ActivityLog
        {
            ActionType = "MEMBER",
            Details = $"Registered {member.MemberType} member '{member.FullName}' ({member.UniversityID}).",
            LoggedAt = DateTime.Now
        });

        return (true, $"Member '{member.FullName}' registered successfully.");
    }

    public (bool Success, string Message) UpdateMember(Member member)
    {
        Member? existing = _memberRepo.GetById(member.MemberID);
        if (existing == null)
        {
            return (false, "Selected member was not found.");
        }

        ValidationResult validation = _validation.ValidateMemberInput(member, editingMemberId: member.MemberID);
        if (!validation.IsValid)
        {
            return (false, validation.ErrorMessage);
        }

        member.UniversityID = member.UniversityID.Trim().ToUpperInvariant();
        member.FullName = member.FullName.Trim();
        member.Email = member.Email.Trim();
        member.Phone = member.Phone.Trim();

        _memberRepo.Update(member);
        _logRepo.Insert(new ActivityLog
        {
            ActionType = "MEMBER",
            Details = $"Updated member '{member.FullName}' ({member.MemberType}, {(member.IsActive ? "Active" : "Suspended")}).",
            LoggedAt = DateTime.Now
        });

        return (true, $"Member '{member.FullName}' updated.");
    }

    public (bool Success, string Message) DeleteMember(int memberId)
    {
        Member? existing = _memberRepo.GetById(memberId);
        if (existing == null)
        {
            return (false, "Selected member was not found.");
        }

        int openLoans = _borrowRepo.CountActiveLoansByMember(memberId);
        if (openLoans > 0)
        {
            return (false, $"Cannot delete '{existing.FullName}' while they have {openLoans} unreturned book(s).");
        }

        _memberRepo.Delete(memberId);
        _logRepo.Insert(new ActivityLog
        {
            ActionType = "WARNING",
            Details = $"Removed member '{existing.FullName}' ({existing.UniversityID}).",
            LoggedAt = DateTime.Now
        });

        return (true, $"Member '{existing.FullName}' deleted.");
    }
}
