using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Retask.Domain.Constants;

namespace Retask.Application.Services;

public class CurrentUserService : Interfaces.ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int? UserId
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier);
            return int.TryParse(claim?.Value, out var userId) ? userId : null;
        }
    }

    public bool IsAdmin
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimsConstants.IsAdmin);
            return bool.TryParse(claim?.Value, out var isAdmin) && isAdmin;
        }
    }

    public bool IsAuthenticated => UserId is not null;

    public bool CanAccess(int ownerId)
    {
        return IsAdmin || UserId == ownerId;
    }
}
