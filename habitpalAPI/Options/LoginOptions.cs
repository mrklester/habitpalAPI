using System.ComponentModel.DataAnnotations;

namespace habitpalAPI.Options;

/// <summary>
/// The one account that can use the API. Never put these values in appsettings.json: use user secrets
/// on your computer and environment variables (Auth__Username and so on) on the server.
/// </summary>
public class LoginOptions
{
    public const string SectionName = "Auth";

    [Required(ErrorMessage = "Set Auth:Username.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Set Auth:Password.")]
    [MinLength(12, ErrorMessage = "Auth:Password needs at least 12 characters.")]
    public string Password { get; set; } = string.Empty;

    /// <summary>Signs the login tokens. Changing it logs out every device.</summary>
    [Required(ErrorMessage = "Set Auth:TokenKey.")]
    [MinLength(32, ErrorMessage = "Auth:TokenKey needs at least 32 characters.")]
    public string TokenKey { get; set; } = string.Empty;
}
