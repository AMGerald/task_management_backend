namespace TaskManagement.Application.Features.Auth.Commands.Login;

public record LoginResult(int Id, string Username, string Email, string AccessToken, string RefreshToken);
