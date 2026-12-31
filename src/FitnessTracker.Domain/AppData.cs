using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;

namespace FitnessTracker.Domain;

public sealed record AppData
{
    public static AppData Empty { get; } = new();

    public SavedExercises OwnExercises { get; init; } = SavedExercises.Empty;

    public TrainingPlans TrainingPlans { get; init; } = TrainingPlans.Empty;
}
