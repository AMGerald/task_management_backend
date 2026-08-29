using System;
using FluentValidation;
using TaskManagement.Application.Abstractions.Persistence;
using TaskManagement.Application.Abstractions.Security;
using TaskManagement.Application.Common;
using RefreshTokenEntity = TaskManagement.Domain.Entities.RefreshToken;

namespace TaskManagement.Application.Features.Auth.Commands.RefreshToken;

public class RefreshTokenHandler
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITokenService _tokenService;
    private readonly IValidator<RefreshTokenCommand> _validator;
    private readonly JwtSettings _jwtSettings;

    public RefreshTokenHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IUnitOfWork unitOfWork,
        ITokenService tokenService,
        IValidator<RefreshTokenCommand> validator,
        JwtSettings jwtSettings)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
        _tokenService = tokenService;
        _validator = validator;
        _jwtSettings = jwtSettings;
    }

    public async Task<RefreshTokenResult> Handle(RefreshTokenCommand command, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);

        var tokenHash = _tokenService.HashRefreshToken(command.RefreshToken);
        var stored = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

        if (stored is null)
            throw new UnauthorizedAccessException("Refresh token inválido.");

        if (stored.RevokedAt is not null)
        {
            var activeTokens = await _refreshTokenRepository.GetActiveByUserIdAsync(stored.UserId, cancellationToken);
            foreach (var activeToken in activeTokens)
            {
                activeToken.RevokedAt = DateTime.UtcNow;
                _refreshTokenRepository.Update(activeToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedAccessException("Refresh token inválido.");
        }

        if (stored.ExpiresAt <= DateTime.UtcNow)
            throw new UnauthorizedAccessException("Refresh token inválido.");

        stored.RevokedAt = DateTime.UtcNow;
        _refreshTokenRepository.Update(stored);

        var rawRefreshToken = _tokenService.GenerateRefreshTokenValue();
        var newRefreshToken = new RefreshTokenEntity
        {
            UserId = stored.UserId,
            TokenHash = _tokenService.HashRefreshToken(rawRefreshToken),
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays)
        };

        await _refreshTokenRepository.AddAsync(newRefreshToken, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        stored.ReplacedByTokenId = newRefreshToken.Id;
        _refreshTokenRepository.Update(stored);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var accessToken = _tokenService.GenerateAccessToken(stored.User);

        return new RefreshTokenResult(stored.User.Id, stored.User.Username, stored.User.Email, accessToken, rawRefreshToken);
    }
}
