namespace EduHub.Ch02.Domain;

public sealed class Event
{
    private readonly HashSet<Guid> _registeredMemberIds = [];
    private readonly HashSet<Guid> _checkedInMemberIds = [];

    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid ClubId { get; init; }
    public string Title { get; init; } = string.Empty;
    public DateTime Date { get; init; }

    public IReadOnlyCollection<Guid> RegisteredMemberIds => _registeredMemberIds;
    public IReadOnlyCollection<Guid> CheckedInMemberIds => _checkedInMemberIds;

    public void Register(Guid memberId)
    {
        if (memberId == Guid.Empty)
            throw new ArgumentException("Member id is required.", nameof(memberId));

        _registeredMemberIds.Add(memberId);
    }

    public void CheckIn(Guid memberId)
    {
        if (!_registeredMemberIds.Contains(memberId))
            throw new InvalidOperationException("Member is not registered for this event.");

        _checkedInMemberIds.Add(memberId);
    }
}