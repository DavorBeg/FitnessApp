using System.Security.Claims;
using fitnessApp.YARP.Common;
using fitnessApp.YARP.Helpers;
using Microsoft.Extensions.Options;

namespace fitnessApp.YARP.Application.Middlewares;

/// <summary>
/// Authentication middleware
/// </summary>
public class AuthMiddleware : IMiddleware
{
    private AppSettings _appSettings;
    
    public AuthMiddleware(IOptions<AppSettings>  settings)
    {
        _appSettings = settings.Value;
    }
    
    public  async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        var authToken = context.Request.Headers["Authorization"].FirstOrDefault();
        if (authToken != null)
        {
            if (JwtHelper.ValidateToken(authToken, _appSettings.SecretKey, out var payload))
            {
                var roles = new List<Claim>();
                foreach (var role in payload.roles)
                {
                    roles.Add(new Claim(ClaimTypes.Role, role));
                }
                var claims = new[] { 
                    new Claim(ClaimTypes.NameIdentifier, payload!.userId),
                    new Claim(ClaimTypes.Sid, payload.tenantId),
                    new Claim(ClaimTypes.Expiration, payload.exp.ToString())
                }.Concat(roles);
                
                context.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Custom"));
                context.Request.Headers["X-UserId"] = payload.userId;
                context.Request.Headers["X-TenantId"] = payload.tenantId;
                context.Request.Headers["X-UserRoles"] = string.Join(',', roles);
            }
        }
        
        await next(context);
    }
}