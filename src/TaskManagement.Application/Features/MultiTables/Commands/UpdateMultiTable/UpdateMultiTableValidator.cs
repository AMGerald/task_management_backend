using FluentValidation;

namespace TaskManagement.Application.Features.MultiTables.Commands.UpdateMultiTable;

public class UpdateMultiTableValidator : AbstractValidator<UpdateMultiTableCommand>
{
    public UpdateMultiTableValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Value).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ParentId).GreaterThan(0).When(x => x.ParentId.HasValue);
    }
}
