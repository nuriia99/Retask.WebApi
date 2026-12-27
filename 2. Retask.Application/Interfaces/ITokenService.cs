using Retask.Domain.Entities;

namespace Retask.Application.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(User user);

    GeneratedRefreshToken GenerateRefreshToken();

    string HashRefreshToken(string refreshToken);
}
