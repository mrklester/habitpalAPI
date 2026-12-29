using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using habitpalAPI.Models.DTOs;
using habitpalAPI.Options;
using habitpalAPI.Services.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace habitpalAPI.Services;

public class AuthService(IOptions<LoginOptions> options) : IAuthService
{
    /// <summary>Written into each token and checked on every request.</summary>
    public const string TokenIssuer = "habitpal";

    private static readonly TimeSpan TokenLifetime = TimeSpan.FromDays(30);

    private readonly LoginOptions _account = options.Value;

    public LoginResponse? Login(LoginRequest request)
    {
        // Phones often capitalize the first letter, so the username ignores case.
        var usernameMatches = string.Equals(request.Username.Trim(), _account.Username, StringComparison.OrdinalIgnoreCase);
        if (!PasswordMatches(request.Password) || !usernameMatches) return null;

        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = TokenIssuer,
            Audience = TokenIssuer,
            Subject = new ClaimsIdentity([new Claim(JwtRegisteredClaimNames.Sub, _account.Username)]),
            Expires = DateTime.UtcNow.Add(TokenLifetime),
            SigningCredentials = new SigningCredentials(CreateSigningKey(_account.TokenKey), SecurityAlgorithms.HmacSha256)
        });

        return new LoginResponse(token);
    }

    public static SymmetricSecurityKey CreateSigningKey(string tokenKey) => new(Encoding.UTF8.GetBytes(tokenKey));

    // Compares in constant time, so response times don't give away how much of the password was right.
    private bool PasswordMatches(string password) =>
        CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(password)),
            SHA256.HashData(Encoding.UTF8.GetBytes(_account.Password)));
}
