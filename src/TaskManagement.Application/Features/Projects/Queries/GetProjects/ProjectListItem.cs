using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Projects.Queries.GetProjects;

public record ProjectListItem(int Id, string Title, string Description, ProjectType Type, int CreatedById);
