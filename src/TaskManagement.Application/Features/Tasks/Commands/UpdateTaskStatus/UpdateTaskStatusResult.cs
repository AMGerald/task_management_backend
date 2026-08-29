using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Tasks.Commands.UpdateTaskStatus;

public record UpdateTaskStatusResult(int Id, TaskItemStatus Status, DateTime? DateCompleted);
