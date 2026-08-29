using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Projects.Commands.CreateProject;

public record CreateProjectResult(int Id, string Title, string Description, ProjectType Type, int CreatedById);
