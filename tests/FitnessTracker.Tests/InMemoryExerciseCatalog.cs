using FitnessTracker.App.Catalog;
using FitnessTracker.Domain.Exercises;

namespace FitnessTracker.Tests;

public sealed class InMemoryExerciseCatalog(params Exercise[] exercises) : IExerciseCatalog
{
    public Task<IReadOnlyList<Exercise>> LoadAsync() => Task.FromResult<IReadOnlyList<Exercise>>(exercises);
}
