using FluentValidation;

namespace TaskManagement.Application.Features.MultiTables.Queries.GetMultiTables;

public class GetMultiTablesValidator : AbstractValidator<GetMultiTablesQuery>
{
    public GetMultiTablesValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.Limit).InclusiveBetween(1, 100);
    }
}
