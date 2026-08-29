using System.Text.Json.Serialization;

namespace TaskManagement.Application.Features.Projects.Commands.RemoveProjectMember;

public record RemoveProjectMemberCommand(
    [property: JsonPropertyName("project_id")] int ProjectId,
    [property: JsonPropertyName("user_id")] int UserId);
