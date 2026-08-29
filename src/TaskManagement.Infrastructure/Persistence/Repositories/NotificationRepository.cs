using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence.Repositories;

public class NotificationRepository : Repository<Notification>, INotificationRepository
{
    public NotificationRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<Notification>> GetPagedByUserAsync(
        int userId,
        int? cursorId,
        DateTime? cursorCreatedAt,
        bool? read,
        int limit,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Set<Notification>().Where(n => n.UserId == userId);

        if (read.HasValue)
            query = query.Where(n => n.Read == read.Value);

        if (cursorId.HasValue && cursorCreatedAt.HasValue)
        {
            query = query.Where(n =>
                n.CreatedAt < cursorCreatedAt.Value ||
                (n.CreatedAt == cursorCreatedAt.Value && n.Id < cursorId.Value));
        }

        return await query
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .Take(limit)
            .ToListAsync(cancellationToken);
    }
}