using System.ComponentModel.DataAnnotations;

namespace habitpalAPI.Models.DTOs;

public class LoginRequest
{
    [Required]
    [MaxLength(200)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Password { get; set; } = string.Empty;
}
