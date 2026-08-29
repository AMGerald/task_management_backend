using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Abstractions.Persistence;

public interface IProjectRepository : IRepository<Project>
{
    Task<(List<Project> Projects, int TotalCount)> GetPagedAsync(
        int userId,
        bool owner,
        int page,
        int limit,
        CancellationToken cancellationToken = default);
}
