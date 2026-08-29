namespace TaskManagement.Application.Features.Projects.Queries.GetProjectMembers;

public record ProjectMemberItem(int Id, string Username, string Name, string LastName, string Email, bool IsOwner);
