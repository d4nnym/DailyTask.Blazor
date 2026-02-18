namespace DailyTask.Blazor.Models.Projects;

public sealed record ProjectResponse(Guid Id, string Name, string? Description, DateTime CreatedAtUtc);
