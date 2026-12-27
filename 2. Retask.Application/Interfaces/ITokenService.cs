using Retask.Domain.Entities;

namespace Retask.Application.Interfaces;

public interface ITokenService
{
    string GenerateToken(User user);
}
