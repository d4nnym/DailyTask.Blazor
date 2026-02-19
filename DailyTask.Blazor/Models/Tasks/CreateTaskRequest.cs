namespace DailyTask.Blazor.Models.Tasks;

public sealed record CreateTaskRequest(string Title, string? Notes, DateTime? DueAtUtc);