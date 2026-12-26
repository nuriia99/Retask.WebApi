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
            return claim is not null ? int.Parse(claim.Value) : null;
        }
    }

    public bool IsAdmin
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimsConstants.IsAdmin);
            return claim?.Value == "true";
        }
    }
}
