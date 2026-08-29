using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTasksByProject;

public record TaskListItem(
    int Id,
    string Name,
    string Description,
    DateTime StartDate,
    DateTime EndDate,
    TaskItemStatus Status,
    bool IsLapsed,
    string UserAssignedName,
    int AttachmentsCount);
