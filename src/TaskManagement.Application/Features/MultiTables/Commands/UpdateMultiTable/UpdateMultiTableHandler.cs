using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;

namespace TaskManagement.Application.Features.MultiTables.Commands.UpdateMultiTable;

public class UpdateMultiTableHandler
{
    private readonly IMultiTableRepository _multiTableRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<UpdateMultiTableCommand> _validator;

    public UpdateMultiTableHandler(
        IMultiTableRepository multiTableRepository,
        IUnitOfWork unitOfWork,
        IValidator<UpdateMultiTableCommand> validator)
    {
        _multiTableRepository = multiTableRepository;
        _unitOfWork = unitOfWork;
        _validator = validator;
    }

    public async Task<UpdateMultiTableResult> Handle(UpdateMultiTableCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var entity = await _multiTableRepository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Registro no encontrado.");

        if (command.ParentId.HasValue)
        {
            if (command.ParentId.Value == entity.Id)
                throw new InvalidOperationException("Un registro no puede ser su propio padre.");

            _ = await _multiTableRepository.GetByIdAsync(command.ParentId.Value, cancellationToken)
                ?? throw new KeyNotFoundException("El registro padre no existe.");

            entity.ParentId = command.ParentId.Value;
        }

        entity.Name = command.Name;
        entity.Value = command.Value;

        _multiTableRepository.Update(entity);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UpdateMultiTableResult(entity.Id, entity.Name, entity.Value, entity.ParentId);
    }
}
