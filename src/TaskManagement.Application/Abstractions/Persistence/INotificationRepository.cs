using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Abstractions.Persistence;

public interface INotificationRepository : IRepository<Notification>
{
    Task<List<Notification>> GetPagedByUserAsync(
        int userId,
        int? cursorId,
        DateTime? cursorCreatedAt,
        bool? read,
        int limit,
        CancellationToken cancellationToken = default);
}