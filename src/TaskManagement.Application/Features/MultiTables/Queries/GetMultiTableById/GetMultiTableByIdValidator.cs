using FluentValidation;

namespace TaskManagement.Application.Features.MultiTables.Queries.GetMultiTableById;

public class GetMultiTableByIdValidator : AbstractValidator<GetMultiTableByIdQuery>
{
    public GetMultiTableByIdValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
