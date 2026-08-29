using FluentValidation;

namespace TaskManagement.Application.Features.Projects.Queries.GetProjectById;

public class GetProjectByIdValidator : AbstractValidator<GetProjectByIdQuery>
{
    public GetProjectByIdValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
