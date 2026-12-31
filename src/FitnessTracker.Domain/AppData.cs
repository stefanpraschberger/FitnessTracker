using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Domain.Trainings;

namespace FitnessTracker.Domain;

public sealed record AppData
{
    public static AppData Empty { get; } = new();

    public SavedExercises OwnExercises { get; init; } = SavedExercises.Empty;

    public TrainingPlans TrainingPlans { get; init; } = TrainingPlans.Empty;

    public IReadOnlyList<FinishedTraining> FinishedTrainings { get; init; } = [];
}
