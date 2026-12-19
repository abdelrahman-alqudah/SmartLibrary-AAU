using SmartLibrary.Models;

namespace SmartLibrary.Data;

public interface IMemberRepository
{
    List<Member> GetAll();
    Member? GetById(int memberId);
    List<Member> Search(string? query, MemberType? typeFilter, bool activeOnly);
    bool UniversityIdExists(string universityId, int? excludeMemberId = null);
    int Insert(Member member);
    void Update(Member member);
    void Delete(int memberId);
}
