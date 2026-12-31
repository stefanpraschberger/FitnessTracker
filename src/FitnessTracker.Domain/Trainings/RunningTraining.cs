using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;

namespace FitnessTracker.Domain.Trainings;

public sealed record RunningTraining(
    string PlanId,
    string DayId,
    string DayName,
    DateOnly Date,
    IReadOnlyList<TrainingExercise> Exercises)
{
    public static RunningTraining Start(
        TrainingPlan plan, TrainingDay day, ExerciseLibrary library, TrainingHistory history, DateOnly today) =>
        new(plan.Id, day.Id, day.Name, today, [.. day.Exercises.Select(planned => Prefill(planned.Main, library, history))]);

    private static TrainingExercise Prefill(ExerciseTarget target, ExerciseLibrary library, TrainingHistory history)
    {
        var exercise = library.Find(target.ExerciseId)
            ?? throw new InvalidOperationException($"Unknown exercise: {target.ExerciseId}.");
        return new(exercise.Id, exercise.Name, exercise.CountingMode, history.PrefillSets(exercise.Id, target.Sets, target.Amount))
        {
            Comment = target.Comment,
        };
    }
}
