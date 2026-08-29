namespace TaskManagement.Application.Features.Projects.Queries.GetProjects;

public record GetProjectsQuery(int Page = 1, int Limit = 10, bool Owner = true);
