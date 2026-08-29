namespace TaskManagement.Application.Features.Users.Queries.GetUsers;

public record GetUsersQuery(int Page = 1, int Limit = 10, string? Search = null);
