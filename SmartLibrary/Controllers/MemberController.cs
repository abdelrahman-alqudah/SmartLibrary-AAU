using SmartLibrary.Models;
using SmartLibrary.Services;

namespace SmartLibrary.Controllers;

/// <summary>
/// MVC Controller mediating between MemberManagerForm and MemberService.
/// </summary>
public sealed class MemberController
{
    private readonly IMemberService _memberService;

    public MemberController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public List<Member> LoadAllMembers() => _memberService.GetAllMembers();

    public List<Member> SearchMembers(string? query, MemberType? typeFilter, bool activeOnly = false) =>
        _memberService.SearchMembers(query, typeFilter, activeOnly);

    public string GetTierPolicySummary(MemberType type) =>
        _memberService.GetTierPolicySummary(type);

    public int GetActiveLoanCount(int memberId) =>
        _memberService.GetActiveLoanCount(memberId);

    public (bool Success, string Message) AddMember(Member member) =>
        _memberService.AddMember(member);

    public (bool Success, string Message) UpdateMember(Member member) =>
        _memberService.UpdateMember(member);

    public (bool Success, string Message) DeleteMember(int memberId) =>
        _memberService.DeleteMember(memberId);
}
