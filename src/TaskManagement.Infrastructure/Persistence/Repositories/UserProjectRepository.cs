using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence.Repositories;

public class UserProjectRepository : Repository<UserProject>, IUserProjectRepository
{
    public UserProjectRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<UserProject?> GetAsync(int projectId, int userId, CancellationToken cancellationToken = default)
        => await Context.Set<UserProject>()
            .FirstOrDefaultAsync(up => up.ProjectId == projectId && up.UserId == userId, cancellationToken);

    public async Task<List<UserProject>> GetByProjectIdAsync(int projectId, CancellationToken cancellationToken = default)
        => await Context.Set<UserProject>()
            .Where(up => up.ProjectId == projectId)
            .Include(up => up.User)
            .ToListAsync(cancellationToken);
}
