using System.ComponentModel.DataAnnotations;

namespace habitpalAPI.Models.DTOs;

public class CreateBookRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Author { get; set; } = string.Empty;

    [Range(0, 99999)]
    public int LastPage { get; set; }
}
