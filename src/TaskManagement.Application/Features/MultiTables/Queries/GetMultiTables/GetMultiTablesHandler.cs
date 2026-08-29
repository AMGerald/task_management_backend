using System.Linq;
using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Common;

namespace TaskManagement.Application.Features.MultiTables.Queries.GetMultiTables;

public class GetMultiTablesHandler
{
    private readonly IMultiTableRepository _multiTableRepository;
    private readonly IValidator<GetMultiTablesQuery> _validator;

    public GetMultiTablesHandler(IMultiTableRepository multiTableRepository, IValidator<GetMultiTablesQuery> validator)
    {
        _multiTableRepository = multiTableRepository;
        _validator = validator;
    }

    public async Task<PagedResult<MultiTableListItem>> Handle(GetMultiTablesQuery query, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        var (items, totalCount) = await _multiTableRepository.GetPagedAsync(query.Page, query.Limit, query.Search, cancellationToken);

        var result = items
            .Select(m => new MultiTableListItem(m.Id, m.Name, m.Value, m.ParentId))
            .ToList();

        return new PagedResult<MultiTableListItem>(result, query.Page, query.Limit, totalCount);
    }
}
