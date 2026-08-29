using FluentValidation;

namespace TaskManagement.Application.Features.Projects.Commands.DeleteProject;

public class DeleteProjectValidator : AbstractValidator<DeleteProjectCommand>
{
    public DeleteProjectValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
