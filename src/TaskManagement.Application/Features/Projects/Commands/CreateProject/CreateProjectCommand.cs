using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Projects.Commands.CreateProject;

public record CreateProjectCommand(string Title, string Description, ProjectType Type);
