namespace EduHub.Ch02.Domain;

public sealed record Registration(Guid EventId, Guid MemberId, DateTime RegisteredAt);