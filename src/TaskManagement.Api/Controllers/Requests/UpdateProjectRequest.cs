using TaskManagement.Domain.Entities;

namespace TaskManagement.Api.Controllers.Requests;

public record UpdateProjectRequest(string Title, string Description, ProjectType Type);
