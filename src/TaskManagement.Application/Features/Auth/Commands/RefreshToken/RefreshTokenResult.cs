namespace TaskManagement.Application.Features.Auth.Commands.RefreshToken;

public record RefreshTokenResult(int Id, string Username, string Email, string AccessToken, string RefreshToken);
