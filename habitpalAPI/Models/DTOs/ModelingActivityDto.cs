namespace habitpalAPI.Models.DTOs;

/// <summary>Uses the frontend's names: Drill is what was done, and Date is the day it was done.</summary>
public record ModelingActivityDto(int Id, string Type, string Drill, DateOnly Date, byte Impact);
