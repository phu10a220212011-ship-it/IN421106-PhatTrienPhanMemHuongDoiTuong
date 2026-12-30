using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Tests.Domain;

public sealed class ClubTests
{
    [Fact]
    public void Create_WithValidName_ReturnsClubWithNameAndNewId()
    {
        const string name = "Tech Club";

        var club = Club.Create(name, "Câu lạc bộ công nghệ");

        Assert.Equal(name, club.Name);
        Assert.NotEqual(Guid.Empty, club.Id);
    }

    [Fact]
    public void Create_EmptyName_ThrowsArgumentException()
    {
        var act = () => Club.Create("   ", "Mô tả");

        Assert.Throws<ArgumentException>(act);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(49, true)]
    [InlineData(50, false)]
    public void HasRoom_DependsOnCurrentMemberCount(int count, bool expected)
    {
        var club = Club.Create("Tech Club", "Mô tả");

        var result = club.HasRoom(count);

        Assert.Equal(expected, result);
    }
}