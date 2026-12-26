using Retask.Application.Interfaces;

namespace Retask.Application.Tests.Fakes;

internal sealed class FakeCurrentUserService : ICurrentUserService
{
    public int? UserId { get; set; }

    public bool IsAdmin { get; set; }
}
