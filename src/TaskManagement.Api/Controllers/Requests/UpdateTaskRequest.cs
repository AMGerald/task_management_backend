namespace TaskManagement.Api.Controllers.Requests;

public record UpdateTaskRequest(
    string Name,
    string Description,
    DateTime? StartDate,
    DateTime? EndDate,
    int? UserAssignedId);
