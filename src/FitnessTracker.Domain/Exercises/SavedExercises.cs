namespace FitnessTracker.Domain.Exercises;

public sealed record SavedExercises(IReadOnlyList<Exercise> Exercises)
{
    public static SavedExercises Empty { get; } = new([]);
}
