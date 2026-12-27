using Retask.Application.Interfaces;

namespace Retask.Application.Tests.Fakes;

internal sealed class FakeCurrentUserService : ICurrentUserService
{
    public int? UserId { get; set; }

    public bool IsAdmin { get; set; }

    public bool IsAuthenticated => UserId is not null;

    public bool CanAccess(int ownerId) => IsAdmin || UserId == ownerId;
}
