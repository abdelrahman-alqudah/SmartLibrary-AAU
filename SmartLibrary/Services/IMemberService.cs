using SmartLibrary.Models;

namespace SmartLibrary.Services;

public interface IMemberService
{
    List<Member> GetAllMembers();
    List<Member> SearchMembers(string? query, MemberType? typeFilter, bool activeOnly = false);
    Member? GetMemberById(int memberId);
    string GetTierPolicySummary(MemberType type);
    int GetActiveLoanCount(int memberId);
    (bool Success, string Message) AddMember(Member member);
    (bool Success, string Message) UpdateMember(Member member);
    (bool Success, string Message) DeleteMember(int memberId);
}
