using TaskManagement.Application.Common;

namespace TaskManagement.Application.Features.Tasks.Commands.CreateTask;

public record CreateTaskCommand(
    int ProjectId,
    string Name,
    string Description,
    DateTime? StartDate,
    DateTime EndDate,
    int UserAssignedId,
    List<FileUploadInput> Attachments);
