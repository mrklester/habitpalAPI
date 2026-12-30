namespace habitpalAPI.Models.DTOs;

public record HabitActivityDto(int Id, string Type, string Drill, DateOnly Date, byte Impact);
