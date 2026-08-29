using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Projects.Commands.UpdateProject;

public record UpdateProjectResult(int Id, string Title, string Description, ProjectType Type, int CreatedById);
