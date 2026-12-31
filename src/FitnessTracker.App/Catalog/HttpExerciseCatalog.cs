using System.Net.Http.Json;
using FitnessTracker.Domain.Exercises;

namespace FitnessTracker.App.Catalog;

public sealed class HttpExerciseCatalog(HttpClient http) : IExerciseCatalog
{
    private IReadOnlyList<Exercise>? _exercises;

    public async Task<IReadOnlyList<Exercise>> LoadAsync() => _exercises ??= await DownloadAsync();

    private async Task<IReadOnlyList<Exercise>> DownloadAsync()
    {
        var entries = await http.GetFromJsonAsync<CatalogEntry[]>("catalog/exercises.json") ?? [];
        return [.. entries.Select(entry => new Exercise(entry.Id, entry.Name)
        {
            OriginalName = entry.Name,
            Description = entry.Description,
        })];
    }

    private sealed record CatalogEntry(string Id, string Name, string? Description);
}
