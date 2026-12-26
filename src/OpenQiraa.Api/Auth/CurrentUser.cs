using System.Security.Claims;
using OpenQiraa.Application.Common.Interfaces;

namespace OpenQiraa.Api.Auth;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? Id
    {
        get { return _httpContextAccessor.HttpContext?.User.FindFirstValue("sub"); }
    }
}
