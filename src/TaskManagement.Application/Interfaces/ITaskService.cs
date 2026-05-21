using TaskManagement.Application.DTOs.Tasks;

namespace TaskManagement.Application.Interfaces;

public interface ITaskService
{
    Task<TaskResponse> CreateAsync(Guid projectId, CreateTaskRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskResponse>> GetByProjectAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<TaskResponse> UpdateStatusAsync(Guid taskId, UpdateTaskStatusRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid taskId, CancellationToken cancellationToken = default);
}
