using FitnessTracker.Domain.Exercises;

namespace FitnessTracker.App.Catalog;

public interface IExerciseCatalog
{
    Task<IReadOnlyList<Exercise>> LoadAsync();
}
