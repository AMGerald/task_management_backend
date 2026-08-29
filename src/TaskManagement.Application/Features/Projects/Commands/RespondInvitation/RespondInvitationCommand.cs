using System.Text.Json.Serialization;

namespace TaskManagement.Application.Features.Projects.Commands.RespondInvitation;

public record RespondInvitationCommand(
    [property: JsonPropertyName("invitation_id")] int InvitationId,
    [property: JsonPropertyName("response")] bool Response);
