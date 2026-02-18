using System.Net.Http.Json;
using DailyTask.Blazor.Models.Projects;

namespace DailyTask.Blazor.Services;

public sealed class ProjectsApiClient(IHttpClientFactory factory)
{
    private readonly HttpClient _http = factory.CreateClient("DailyTaskApi");

    public async Task<IReadOnlyList<ProjectResponse>> GetAllAsync(CancellationToken ct = default)
        => await _http.GetFromJsonAsync<List<ProjectResponse>>("api/projects", ct) ?? [];

    public async Task<ProjectResponse> CreateAsync(CreateProjectRequest request, CancellationToken ct = default)
    {
        var resp = await _http.PostAsJsonAsync("api/projects", request, ct);
        resp.EnsureSuccessStatusCode();

        return (await resp.Content.ReadFromJsonAsync<ProjectResponse>(cancellationToken: ct))!;
    }
}
