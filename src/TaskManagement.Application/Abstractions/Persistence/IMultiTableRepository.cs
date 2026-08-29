using System;
using System.Collections.Generic;
using System.Text;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Abstractions.Persistence;

public interface IMultiTableRepository : IRepository<MultiTable>
{
    Task<(List<MultiTable> Items, int TotalCount)> GetPagedAsync(
        int page,
        int limit,
        string? search,
        CancellationToken cancellationToken = default);

    Task<MultiTable?> GetByKeyAsync(string key, CancellationToken cancellationToken = default);
}
