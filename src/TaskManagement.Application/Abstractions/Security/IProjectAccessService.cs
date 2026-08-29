using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Abstractions.Security;

public interface IProjectAccessService
{
    Task<bool> IsMemberAsync(Project project, int userId, CancellationToken cancellationToken = default);

    Task EnsureMemberAsync(Project project, int userId, CancellationToken cancellationToken = default);

    Task<bool> CanManageTasksAsync(Project project, int userId, CancellationToken cancellationToken = default);

    Task EnsureCanManageTasksAsync(Project project, int userId, CancellationToken cancellationToken = default);
}
