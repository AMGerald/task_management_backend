using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Domain.Entities;

namespace TaskManagement.Infrastructure.Persistence.Repositories;

public class MultiTableRepository : Repository<MultiTable>, IMultiTableRepository
{
    public MultiTableRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<(List<MultiTable> Items, int TotalCount)> GetPagedAsync(
        int page,
        int limit,
        string? search,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Set<MultiTable>().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(m => EF.Functions.ILike(m.Name, $"%{search}%"));

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderBy(m => m.Name)
            .Skip((page - 1) * limit)
            .Take(limit)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<MultiTable?> GetByKeyAsync(string key, CancellationToken cancellationToken = default)
        => await Context.Set<MultiTable>().FirstOrDefaultAsync(m => m.Key == key, cancellationToken);
}
