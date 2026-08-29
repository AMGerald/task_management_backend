using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Tasks.Commands.UpdateTask;

public record UpdateTaskResult(
    int Id,
    string Name,
    string Description,
    DateTime StartDate,
    DateTime EndDate,
    DateTime CreatedAt,
    TaskItemStatus Status,
    int ProjectId,
    int UserAssignedId,
    int CreatedById,
    List<AttachmentResult> Attachments);
