using TaskManagement.Domain.Entities;

namespace TaskManagement.Api.Controllers.Requests;

public record UpdateTaskStatusRequest(TaskItemStatus Status);
