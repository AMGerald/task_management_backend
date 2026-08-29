using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Abstractions.Persistence;

public interface IAttachmentRepository : IRepository<Attachment>
{
    Task<Attachment?> GetDetailByIdAsync(int id, CancellationToken cancellationToken = default);
}
