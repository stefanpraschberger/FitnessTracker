using FitnessTracker.Domain.Exercises;

namespace FitnessTracker.Domain;

public sealed record AppData
{
    public static AppData Empty { get; } = new();

    public ExerciseLibrary OwnExercises { get; init; } = ExerciseLibrary.Empty;
}
