using System.ComponentModel.DataAnnotations;

namespace habitpalAPI.Models.DTOs;

public class UpdateAiHabitNoteRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Range(0, 5)]
    public byte Impact { get; set; }
}
