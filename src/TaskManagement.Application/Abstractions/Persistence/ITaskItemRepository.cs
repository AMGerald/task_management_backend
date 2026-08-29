using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Abstractions.Persistence;

public interface ITaskItemRepository : IRepository<TaskItem>
{
    Task<(List<TaskItem> Tasks, int TotalCount)> GetPagedByProjectAsync(
        int projectId,
        int page,
        int limit,
        int? userAssignedId,
        TaskItemStatus? status,
        bool isLapsed,
        CancellationToken cancellationToken = default);

    Task<TaskItem?> GetDetailByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<List<TaskItem>> GetLapseCandidatesAsync(DateTime asOf, CancellationToken cancellationToken = default);

    Task<List<TaskItem>> GetDueSoonCandidatesAsync(DateTime now, DateTime threshold, CancellationToken cancellationToken = default);
}
