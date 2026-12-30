
using Moq;
using Xunit;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using EduHub.Application.Clubs.Commands;

namespace EduHub.Tests;

public class ClubHandlerTests
{
    [Fact]
    public async Task CreateClub_ValidData_ShouldAddClub()
    {
        // Arrange
        var mockRepository = new Mock<IClubRepository>();

        var handler = new CreateClubCommandHandler(
            mockRepository.Object);

        var command = new CreateClubCommand(
            "CLB Lap Trinh",
            "Cau lac bo lap trinh C#");

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("CLB Lap Trinh", result.Name);

        mockRepository.Verify(
            x => x.AddAsync(
                It.IsAny<Club>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateClub_EmptyName_ShouldThrowException()
    {
        // Arrange
        var mockRepository = new Mock<IClubRepository>();

        var handler = new CreateClubCommandHandler(
            mockRepository.Object);

        var command = new CreateClubCommand("", "Test");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            () => handler.HandleAsync(command));

        mockRepository.Verify(
            x => x.AddAsync(
                It.IsAny<Club>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteClub_ExistingClub_ShouldDelete()
    {
        // Arrange
        var mockRepository = new Mock<IClubRepository>();

        var club = Club.Create(
            "CLB Lap Trinh",
            "Test");

        mockRepository
            .Setup(x => x.GetByIdAsync(
                club.Id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(club);

        var handler = new DeleteClubCommandHandler(
            mockRepository.Object);

        var command = new DeleteClubCommand(club.Id);

        // Act
        await handler.HandleAsync(command);

        // Assert
        mockRepository.Verify(
            x => x.DeleteAsync(
                club.Id,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteClub_NotFound_ShouldThrowException()
    {
        // Arrange
        var mockRepository = new Mock<IClubRepository>();

        var id = Guid.NewGuid();

        mockRepository
            .Setup(x => x.GetByIdAsync(
                id,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Club?)null);

        var handler = new DeleteClubCommandHandler(
            mockRepository.Object);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => handler.HandleAsync(
                new DeleteClubCommand(id)));

        mockRepository.Verify(
            x => x.DeleteAsync(
                It.IsAny<Guid>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
}
