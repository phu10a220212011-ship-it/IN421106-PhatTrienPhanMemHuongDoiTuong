using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

public sealed class InMemoryMemberRepository : IMemberRepository
{
    private readonly List<Member> _members = [];

    public void Add(Member member) => _members.Add(member);
    public Member? GetById(Guid id) => _members.FirstOrDefault(m => m.Id == id);
    public IReadOnlyList<Member> GetAll() => _members.AsReadOnly();
}