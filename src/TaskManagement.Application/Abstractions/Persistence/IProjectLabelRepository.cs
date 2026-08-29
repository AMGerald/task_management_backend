using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Abstractions.Persistence;

public interface IProjectLabelRepository
{
    Task<ProjectLabel?> GetAsync(int projectId, int labelId, CancellationToken cancellationToken = default);
    Task<List<ProjectLabel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(ProjectLabel entity, CancellationToken cancellationToken = default);
    void Remove(ProjectLabel entity);
}
