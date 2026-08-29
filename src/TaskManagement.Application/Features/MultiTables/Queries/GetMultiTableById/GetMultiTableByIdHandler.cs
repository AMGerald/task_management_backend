using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;

namespace TaskManagement.Application.Features.MultiTables.Queries.GetMultiTableById;

public class GetMultiTableByIdHandler
{
    private readonly IMultiTableRepository _multiTableRepository;
    private readonly IValidator<GetMultiTableByIdQuery> _validator;

    public GetMultiTableByIdHandler(IMultiTableRepository multiTableRepository, IValidator<GetMultiTableByIdQuery> validator)
    {
        _multiTableRepository = multiTableRepository;
        _validator = validator;
    }

    public async Task<MultiTableDetailResult> Handle(GetMultiTableByIdQuery query, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        var entity = await _multiTableRepository.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Registro no encontrado.");

        return new MultiTableDetailResult(entity.Id, entity.Name, entity.Value, entity.ParentId);
    }
}
