using System.ComponentModel.DataAnnotations;

namespace habitpalAPI.Models.DTOs;

public class UpdateSpiritualNoteRequest
{
    [Required]
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Range(0, 5)]
    public byte Impact { get; set; }
}
