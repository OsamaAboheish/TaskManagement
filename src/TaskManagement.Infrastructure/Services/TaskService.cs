using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.DTOs.Tasks;
using TaskManagement.Application.Exceptions;
using TaskManagement.Application.Interfaces;
using TaskManagement.Domain.Entities;
using TaskStatusEnum = TaskManagement.Domain.Enums.TaskStatus;
using TaskManagement.Infrastructure.Persistence;

namespace TaskManagement.Infrastructure.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _dbContext;
    private readonly ICurrentUserService _currentUserService;

    public TaskService(AppDbContext dbContext, ICurrentUserService currentUserService)
    {
        _dbContext = dbContext;
        _currentUserService = currentUserService;
    }

    public async Task<TaskResponse> CreateAsync(Guid projectId, CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureProjectOwnershipAsync(projectId, cancellationToken);

        var now = DateTime.UtcNow;
        var task = new ProjectTask
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Status = TaskStatusEnum.Todo,
            ProjectId = projectId,
            CreatedAt = now,
            UpdatedAt = now
        };

        _dbContext.ProjectTasks.Add(task);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToResponse(task);
    }

    public async Task<IReadOnlyList<TaskResponse>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        await EnsureProjectOwnershipAsync(projectId, cancellationToken);

        var tasks = await _dbContext.ProjectTasks
            .AsNoTracking()
            .Where(t => t.ProjectId == projectId)
            .OrderByDescending(t => t.UpdatedAt)
            .ToListAsync(cancellationToken);

        return tasks.Select(MapToResponse).ToList();
    }

    public async Task<TaskResponse> UpdateStatusAsync(Guid taskId, UpdateTaskStatusRequest request, CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        var task = await _dbContext.ProjectTasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == taskId && t.Project.UserId == userId, cancellationToken);

        if (task is null)
        {
            throw new NotFoundException("Task not found.");
        }

        if (!Enum.TryParse<TaskStatusEnum>(request.Status, ignoreCase: true, out var status))
        {
            throw new BadRequestException("Invalid task status. Allowed values: Todo, InProgress, Done.");
        }

        task.Status = status;
        task.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(cancellationToken);

        return MapToResponse(task);
    }

    public async Task DeleteAsync(Guid taskId, CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        var task = await _dbContext.ProjectTasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == taskId && t.Project.UserId == userId, cancellationToken);

        if (task is null)
        {
            throw new NotFoundException("Task not found.");
        }

        _dbContext.ProjectTasks.Remove(task);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureProjectOwnershipAsync(Guid projectId, CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        var exists = await _dbContext.Projects
            .AnyAsync(p => p.Id == projectId && p.UserId == userId, cancellationToken);

        if (!exists)
        {
            throw new NotFoundException("Project not found.");
        }
    }

    private Guid GetCurrentUserId()
    {
        if (_currentUserService.UserId is not Guid userId)
        {
            throw new UnauthorizedException("User is not authenticated.");
        }

        return userId;
    }

    private static TaskResponse MapToResponse(ProjectTask task) =>
        new()
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status.ToString(),
            ProjectId = task.ProjectId,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
}
