using TaskManagement.Domain.Entities;

namespace TaskManagement.Application.Abstractions.Security;

public interface ITokenService
{
    string GenerateAccessToken(User user);

    string GenerateRefreshTokenValue();

    string HashRefreshToken(string rawToken);
}
