using System.ComponentModel.DataAnnotations;

namespace habitpalAPI.Models.DTOs;

public class CreateBasketballActivityRequest
{
    [Required]
    [MaxLength(50)]
    public string Type { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Drill { get; set; } = string.Empty;

    // Nullable so a missing date is rejected instead of being saved as 0001-01-01.
    [Required]
    public DateOnly? Date { get; set; }

    [Range(0, 5)]
    public byte Impact { get; set; }
}
