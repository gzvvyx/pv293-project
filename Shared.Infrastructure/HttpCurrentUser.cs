using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Shared.Core.Domain;

namespace Shared.Infrastructure;

public sealed class HttpCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _http;

    public HttpCurrentUser(IHttpContextAccessor http)
    {
        _http = http;
    }

    public bool IsAuthenticated => _http.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

    public Guid UserId
    {
        get
        {
            var value = _http.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (value is null)
                throw new UnauthorizedAccessException();

            return Guid.Parse(value);
        }
    }

    public Guid BasketId
    {
        get
        {
            var value = _http.HttpContext?.User?.FindFirst("basket_id")?.Value;

            if (value is null)
                throw new UnauthorizedAccessException();

            return Guid.Parse(value);
        }
    }
}
