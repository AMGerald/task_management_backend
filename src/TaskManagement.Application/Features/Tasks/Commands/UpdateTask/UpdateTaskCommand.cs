namespace TaskManagement.Application.Features.Tasks.Commands.UpdateTask;

public record UpdateTaskCommand(
    int Id,
    string Name,
    string Description,
    DateTime? StartDate,
    DateTime? EndDate,
    int? UserAssignedId);
