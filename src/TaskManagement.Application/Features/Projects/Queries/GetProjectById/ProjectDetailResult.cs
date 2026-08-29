using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Features.Projects.Queries.GetProjectById;

public record ProjectDetailResult(int Id, string Title, string Description, ProjectType Type, int CreatedById);
