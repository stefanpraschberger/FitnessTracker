using FitnessTracker.Domain.Exercises;

namespace FitnessTracker.Domain.Trainings;

public sealed record TrainingSet(int Amount, decimal? Weight);

public sealed record TrainingExercise(
    string ExerciseId,
    string Name,
    CountingMode CountingMode,
    IReadOnlyList<TrainingSet> Sets)
{
    public string? Comment { get; init; }

    public bool IsDone { get; init; }
}
