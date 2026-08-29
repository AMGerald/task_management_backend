using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence.Repositories;

public class TaskItemRepository : Repository<TaskItem>, ITaskItemRepository
{
    public TaskItemRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<(List<TaskItem> Tasks, int TotalCount)> GetPagedByProjectAsync(
        int projectId,
        int page,
        int limit,
        int? userAssignedId,
        TaskItemStatus? status,
        bool isLapsed,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Set<TaskItem>()
            .Where(t => t.ProjectId == projectId && t.IsLapsed == isLapsed);

        if (userAssignedId.HasValue)
            query = query.Where(t => t.UserAssignedId == userAssignedId.Value);

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var tasks = await query
            .Include(t => t.UserAssigned)
            .Include(t => t.Attachments)
            .AsSplitQuery()
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToListAsync(cancellationToken);

        return (tasks, totalCount);
    }

    public async Task<TaskItem?> GetDetailByIdAsync(int id, CancellationToken cancellationToken = default)
        => await Context.Set<TaskItem>()
            .Include(t => t.Project)
            .Include(t => t.UserAssigned)
            .Include(t => t.Attachments)
            .AsSplitQuery()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<List<TaskItem>> GetLapseCandidatesAsync(DateTime asOf, CancellationToken cancellationToken = default)
        => await Context.Set<TaskItem>()
            .Where(t => !t.IsLapsed && t.Status != TaskItemStatus.Completado && t.EndDate <= asOf)
            .ToListAsync(cancellationToken);

    public async Task<List<TaskItem>> GetDueSoonCandidatesAsync(DateTime now, DateTime threshold, CancellationToken cancellationToken = default)
        => await Context.Set<TaskItem>()
            .Where(t => t.DueSoonNotifiedAt == null && t.Status != TaskItemStatus.Completado && t.EndDate > now && t.EndDate <= threshold)
            .ToListAsync(cancellationToken);
}
