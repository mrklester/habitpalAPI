using System.ComponentModel.DataAnnotations;

namespace habitpalAPI.Models.DTOs;

public class SaveHabitGoalRequest
{
    [Required]
    [MaxLength(200)]
    public string Goal { get; set; } = string.Empty;
}
