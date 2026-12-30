namespace EduHub.Ch02.Domain;

public sealed record CheckIn(Guid EventId, Guid MemberId, DateTime CheckedInAt);