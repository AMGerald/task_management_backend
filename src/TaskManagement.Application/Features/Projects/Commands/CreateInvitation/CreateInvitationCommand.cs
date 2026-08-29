using System.Text.Json.Serialization;

namespace TaskManagement.Application.Features.Projects.Commands.CreateInvitation;

public record CreateInvitationCommand(
    [property: JsonPropertyName("project_id")] int ProjectId,
    [property: JsonPropertyName("email_user_invitated")] string EmailUserInvitated);
