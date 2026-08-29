using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Abstractions.Notifications;

public interface ITaskNotificationService
{
    Task NotifyTaskAssignedAsync(TaskItem task, CancellationToken cancellationToken = default);

    Task NotifyTaskUpdatedAsync(TaskItem task, CancellationToken cancellationToken = default);

    Task NotifyStatusChangedAsync(TaskItem task, int changedByUserId, CancellationToken cancellationToken = default);

    Task NotifyTaskDueSoonAsync(TaskItem task, CancellationToken cancellationToken = default);

    Task FlushPendingAsync(CancellationToken cancellationToken = default);
}
