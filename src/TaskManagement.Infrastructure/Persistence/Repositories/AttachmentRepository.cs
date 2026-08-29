using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence.Repositories;

public class AttachmentRepository : Repository<Attachment>, IAttachmentRepository
{
    public AttachmentRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Attachment?> GetDetailByIdAsync(int id, CancellationToken cancellationToken = default)
        => await Context.Set<Attachment>()
            .Include(a => a.Task)
                .ThenInclude(t => t.Project)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
}
