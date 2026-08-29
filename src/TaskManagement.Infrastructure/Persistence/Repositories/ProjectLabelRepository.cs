using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence.Repositories;

public class ProjectLabelRepository : Repository<ProjectLabel>, IProjectLabelRepository
{
    public ProjectLabelRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<ProjectLabel?> GetAsync(int projectId, int labelId, CancellationToken cancellationToken = default)
        => await Context.Set<ProjectLabel>()
            .FirstOrDefaultAsync(pl => pl.ProjectId == projectId && pl.LabelId == labelId, cancellationToken);
}
