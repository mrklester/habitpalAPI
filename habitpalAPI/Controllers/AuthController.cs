using habitpalAPI.Models.DTOs;
using habitpalAPI.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace habitpalAPI.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService service) : ControllerBase
{
    public const string LoginRateLimit = "login";

    [AllowAnonymous]
    [EnableRateLimiting(LoginRateLimit)]
    [HttpPost("login")]
    public ActionResult<LoginResponse> Login(LoginRequest request)
    {
        var response = service.Login(request);
        return response is null ? Unauthorized() : response;
    }
}
