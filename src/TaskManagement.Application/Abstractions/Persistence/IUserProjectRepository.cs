using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Abstractions.Persistence;

public interface IUserProjectRepository
{
    Task<UserProject?> GetAsync(int projectId, int userId, CancellationToken cancellationToken = default);
    Task<List<UserProject>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<List<UserProject>> GetByProjectIdAsync(int projectId, CancellationToken cancellationToken = default);
    Task AddAsync(UserProject entity, CancellationToken cancellationToken = default);
    void Update(UserProject entity);
    void Remove(UserProject entity);
}
