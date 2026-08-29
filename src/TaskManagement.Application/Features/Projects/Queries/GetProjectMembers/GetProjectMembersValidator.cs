using FluentValidation;

namespace TaskManagement.Application.Features.Projects.Queries.GetProjectMembers;

public class GetProjectMembersValidator : AbstractValidator<GetProjectMembersQuery>
{
    public GetProjectMembersValidator()
    {
        RuleFor(x => x.ProjectId).GreaterThan(0);
    }
}
