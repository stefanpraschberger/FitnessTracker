using FitnessTracker.Domain.Exercises;

namespace FitnessTracker.App.Catalog;

public sealed class HttpExerciseCatalog(HttpClient http) : IExerciseCatalog
{
    public Task<IReadOnlyList<Exercise>> LoadAsync() =>
        throw new NotImplementedException($"Not implemented: {http.BaseAddress}");
}
