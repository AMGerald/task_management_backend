using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Tasks.Queries.GetTaskById;

public record TaskDetailResult(
    int Id,
    string Name,
    string Description,
    DateTime StartDate,
    DateTime EndDate,
    TaskItemStatus Status,
    bool IsLapsed,
    int UserAssignedId,
    string UserAssignedName,
    List<TaskAttachmentItem> Attachments);
