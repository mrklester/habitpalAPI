namespace habitpalAPI.Models.DTOs;

/// <summary>An activity from any habit. Uses the frontend's names: Drill is what was done, and Date is the day it was done.</summary>
public record TodayActivityDto(string HabitSlug, int Id, string Type, string Drill, DateOnly Date, byte Impact);
