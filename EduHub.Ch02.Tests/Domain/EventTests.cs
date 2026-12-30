using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Tests.Domain;

public sealed class EventTests
{
    [Fact]
    public void CheckIn_UnregisteredMember_ThrowsInvalidOperationException()
    {
        var ev = new Event { Title = "Workshop SOLID" };

        var act = () => ev.CheckIn(Guid.NewGuid());

        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void CheckIn_RegisteredMember_Succeeds()
    {
        var ev = new Event { Title = "Workshop SOLID" };
        var memberId = Guid.NewGuid();
        ev.Register(memberId);

        ev.CheckIn(memberId);

        Assert.Contains(memberId, ev.CheckedInMemberIds);
    }

    [Fact]
    public void Register_EmptyMemberId_ThrowsArgumentException()
    {
        var ev = new Event { Title = "Workshop SOLID" };

        var act = () => ev.Register(Guid.Empty);

        Assert.Throws<ArgumentException>(act);
    }
}