using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Abstractions.Persistence;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<(List<User> Users, int TotalCount)> GetPagedAsync(
        int page,
        int limit,
        string? search,
        CancellationToken cancellationToken = default);
}
