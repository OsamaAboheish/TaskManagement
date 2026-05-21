using Moq;
using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskManagement.Infrastructure.Services;
using TaskManagement.UnitTests.Helpers;

namespace TaskManagement.UnitTests.Services;

public class ProjectServiceTests
{
    [Fact]
    public async Task GetByIdAsync_OtherUsersProject_ThrowsNotFoundException()
    {
        await using var db = TestDbContextFactory.Create();

        var ownerId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var projectId = Guid.NewGuid();

        db.Users.AddRange(
            new User { Id = ownerId, Email = "owner@test.com", PasswordHash = "hash", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new User { Id = otherUserId, Email = "other@test.com", PasswordHash = "hash", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });

        db.Projects.Add(new Project
        {
            Id = projectId,
            Name = "Private Project",
            UserId = ownerId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync();

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(x => x.UserId).Returns(otherUserId);

        var projectService = new ProjectService(db, currentUser.Object);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            projectService.GetByIdAsync(projectId));
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOnlyCurrentUserProjects()
    {
        await using var db = TestDbContextFactory.Create();

        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();

        db.Users.AddRange(
            new User { Id = userId, Email = "me@test.com", PasswordHash = "hash", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new User { Id = otherUserId, Email = "other@test.com", PasswordHash = "hash", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });

        db.Projects.AddRange(
            new Project { Id = Guid.NewGuid(), Name = "Mine", UserId = userId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
            new Project { Id = Guid.NewGuid(), Name = "Not Mine", UserId = otherUserId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow });

        await db.SaveChangesAsync();

        var currentUser = new Mock<ICurrentUserService>();
        currentUser.Setup(x => x.UserId).Returns(userId);

        var projectService = new ProjectService(db, currentUser.Object);
        var result = await projectService.GetAllAsync();

        Assert.Single(result);
        Assert.Equal("Mine", result[0].Name);
    }
}
