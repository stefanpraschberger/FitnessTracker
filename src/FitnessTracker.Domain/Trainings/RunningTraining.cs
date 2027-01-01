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
        TrainingPlan plan, TrainingDay day, ExerciseLibrary library, TrainingHistory history, DateOnly date) =>
        new(plan.Id, day.Id, day.Name, date, [.. day.Exercises.Select(planned => Prefill(planned, library, history))]);

    public bool LosesNotesOnFinish => !Exercises.Any(exercise => exercise.IsDone)
        && Exercises.Any(exercise => exercise.Note is not null || exercise.Alternative?.Note is not null);

    public RunningTraining Change(TrainingExercise changed) => Replace(changed.ExerciseId, changed);

    public RunningTraining Switch(string exerciseId) =>
        Replace(exerciseId, Exercises.Single(exercise => exercise.ExerciseId == exerciseId).Switch());

    public bool Contains(string exerciseId) => Exercises.Any(exercise =>
        exercise.ExerciseId == exerciseId || exercise.Alternative?.ExerciseId == exerciseId);

    public RunningTraining Add(string exerciseId, ExerciseLibrary library, TrainingHistory history)
    {
        if (Contains(exerciseId))
        {
            throw new ArgumentException($"Exercise is already part of the training: {exerciseId}.", nameof(exerciseId));
        }

        var exercise = Find(library, exerciseId);
        var last = history.LastDone(exerciseId);
        var defaults = ExerciseTarget.DefaultFor(exercise);
        var sets = history.PrefillSets(exerciseId, last?.Sets.Count ?? defaults.Sets, defaults.Amount);
        if (last is not null)
        {
            sets = [.. sets.Select((set, index) => set with { Amount = last.Sets[index].Amount })];
        }

        return this with
        {
            Exercises = [.. Exercises, new(exercise.Id, exercise.Name, exercise.CountingMode, sets)],
        };
    }

    private static TrainingExercise Prefill(PlannedExercise planned, ExerciseLibrary library, TrainingHistory history)
    {
        var main = Prefill(planned.Main, library, history);
        return planned.Substitute is null
            ? main
            : main with { Alternative = Prefill(planned.Substitute, library, history) with { IsSubstitute = true } };
    }

    private static TrainingExercise Prefill(ExerciseTarget target, ExerciseLibrary library, TrainingHistory history)
    {
        var exercise = Find(library, target.ExerciseId);
        var sets = history.PrefillSets(exercise.Id, target.Sets, target.Amount);
        if (target.MaxAmount is not { } max)
        {
            return new(exercise.Id, exercise.Name, exercise.CountingMode, sets);
        }

        if (history.LastDone(exercise.Id) is { } last && last.CountingMode == exercise.CountingMode)
        {
            sets = [.. sets.Select((set, index) => set with
            {
                Amount = Math.Clamp(last.Sets[Math.Min(index, last.Sets.Count - 1)].Amount, target.Amount, max),
            })];
        }

        return new(exercise.Id, exercise.Name, exercise.CountingMode, sets) { Target = new(target.Amount, max) };
    }

    private static Exercise Find(ExerciseLibrary library, string exerciseId) =>
        library.Find(exerciseId) ?? throw new InvalidOperationException($"Unknown exercise: {exerciseId}.");

    private RunningTraining Replace(string exerciseId, TrainingExercise replacement) => this with
    {
        Exercises = [.. Exercises.Select(exercise => exercise.ExerciseId == exerciseId ? replacement : exercise)],
    };
}
