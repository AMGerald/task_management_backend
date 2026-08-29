using FluentValidation;

namespace TaskManagement.Application.Features.Projects.Queries.GetProjects;

public class GetProjectsValidator : AbstractValidator<GetProjectsQuery>
{
    public GetProjectsValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.Limit).InclusiveBetween(1, 100);
    }
}
