namespace EduHub.Ch02.Domain;

public sealed class Club
{
    public const int MaxMembers = 50;

    private readonly List<Guid> _memberIds = [];

    private Club(Guid id, string name, string description)
    {
        Id = id;
        Name = name;
        Description = description;
    }

    public Guid Id { get; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public IReadOnlyList<Guid> MemberIds => _memberIds;

    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Club name is required.", nameof(name));

        if (name.Length > 100)
            throw new ArgumentException("Club name must not exceed 100 characters.", nameof(name));

        return new Club(Guid.NewGuid(), name.Trim(), description?.Trim() ?? string.Empty);
    }

    public bool HasRoom(int currentMemberCount) => currentMemberCount < MaxMembers;

    public void AddMember(Guid memberId)
    {
        if (memberId == Guid.Empty)
            throw new ArgumentException("Member id is required.", nameof(memberId));

        if (!HasRoom(_memberIds.Count))
            throw new InvalidOperationException("Club has reached maximum capacity.");

        if (!_memberIds.Contains(memberId))
            _memberIds.Add(memberId);
    }
}