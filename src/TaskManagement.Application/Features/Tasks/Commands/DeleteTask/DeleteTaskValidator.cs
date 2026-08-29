using FluentValidation;

namespace TaskManagement.Application.Features.Tasks.Commands.DeleteTask;

public class DeleteTaskValidator : AbstractValidator<DeleteTaskCommand>
{
    public DeleteTaskValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
