using FluentValidation;

namespace TaskManagement.Application.Features.Tasks.Commands.CreateTask;

public class CreateTaskValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskValidator()
    {
        RuleFor(x => x.ProjectId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(200);
        RuleFor(x => x.UserAssignedId).GreaterThan(0);

        RuleFor(x => x)
            .Must(x => x.EndDate > (x.StartDate ?? DateTime.UtcNow))
            .WithName("EndDate")
            .WithMessage("La fecha de fin debe ser posterior a la fecha de inicio.");
    }
}
