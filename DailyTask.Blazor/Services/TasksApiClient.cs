using System.Net.Http.Json;
using DailyTask.Blazor.Models.Tasks;

namespace DailyTask.Blazor.Services;

public sealed class TasksApiClient(IHttpClientFactory factory)
{
    private readonly HttpClient _http = factory.CreateClient("DailyTaskApi");

    public async Task<IReadOnlyList<TaskResponse>> GetByProjectAsync(Guid projectId, CancellationToken ct = default)
        => await _http.GetFromJsonAsync<List<TaskResponse>>($"api/projects/{projectId}/tasks", ct) ?? [];

    public async Task<TaskResponse> CreateAsync(Guid projectId, CreateTaskRequest request, CancellationToken ct = default)
    {
        var resp = await _http.PostAsJsonAsync($"api/projects/{projectId}/tasks", request, ct);
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<TaskResponse>(cancellationToken: ct))!;
    }

    public async Task CompleteAsync(Guid taskId, CancellationToken ct = default)
    {
        var resp = await _http.PatchAsync($"api/tasks/{taskId}/complete", content: null, ct);
        resp.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(Guid taskId, CancellationToken ct = default)
    {
        var resp = await _http.DeleteAsync($"api/tasks/{taskId}", ct);
        resp.EnsureSuccessStatusCode();
    }
}
