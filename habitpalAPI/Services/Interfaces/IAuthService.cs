using habitpalAPI.Models.DTOs;

namespace habitpalAPI.Services.Interfaces;

public interface IAuthService
{
    /// <summary>Returns null when the username or password is wrong.</summary>
    LoginResponse? Login(LoginRequest request);
}
