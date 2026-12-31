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

    public RunningTraining? RunningTraining { get; init; }

    public AppData StartTraining(string dayId, ExerciseLibrary library, DateOnly today)
    {
        if (RunningTraining is not null)
        {
            throw new InvalidOperationException("A training is already running.");
        }

        if (!TrainingPlans.CanStart(dayId, today))
        {
            throw new InvalidOperationException($"Training day cannot be started: {dayId}.");
        }

        var plan = TrainingPlans.ActiveOn(today)!;
        var day = plan.Days.Single(day => day.Id == dayId);
        return this with
        {
            RunningTraining = RunningTraining.Start(plan, day, library, new(FinishedTrainings), today),
        };
    }
}
