using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTasksByProject;

public record GetTasksByProjectQuery(
    int ProjectId,
    int Page = 1,
    int Limit = 10,
    int? UserAssignedId = null,
    TaskItemStatus? Status = null,
    bool IsLapsed = false);
