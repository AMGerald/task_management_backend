using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence.Repositories;

public class ProjectRepository : Repository<Project>, IProjectRepository
{
    public ProjectRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<(List<Project> Projects, int TotalCount)> GetPagedAsync(
        int userId,
        bool owner,
        int page,
        int limit,
        CancellationToken cancellationToken = default)
    {
        var query = owner
            ? Context.Set<Project>().Where(p => p.CreatedById == userId)
            : Context.Set<Project>().Where(p => p.UserProjects.Any(up => up.UserId == userId));

        var totalCount = await query.CountAsync(cancellationToken);

        var projects = await query
            .OrderBy(p => p.Id)
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToListAsync(cancellationToken);

        return (projects, totalCount);
    }
}
