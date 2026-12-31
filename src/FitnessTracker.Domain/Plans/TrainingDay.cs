using FitnessTracker.Domain.Exercises;

namespace FitnessTracker.Domain.Plans;

public sealed record ExerciseTarget(string ExerciseId, int Sets, int Amount, string? Comment = null)
{
    public static ExerciseTarget DefaultFor(Exercise exercise) =>
        new(exercise.Id, 3, exercise.CountingMode == CountingMode.Seconds ? 30 : 10);
}

public sealed record PlannedExercise(ExerciseTarget Main, ExerciseTarget? Substitute = null)
{
    public IEnumerable<ExerciseTarget> Targets => Substitute is null ? [Main] : [Main, Substitute];
}

public sealed record TrainingDay(string Id, string Name)
{
    public IReadOnlyList<PlannedExercise> Exercises { get; init; } = [];

    public bool Contains(string exerciseId) => Targets().Any(target => target.ExerciseId == exerciseId);

    public IEnumerable<ExerciseTarget> Targets() => Exercises.SelectMany(planned => planned.Targets);

    public TrainingDay Add(Exercise exercise)
    {
        EnsureUnused(exercise);
        return this with { Exercises = [.. Exercises, new(ExerciseTarget.DefaultFor(exercise))] };
    }

    public TrainingDay SetSubstitute(string mainExerciseId, Exercise substitute)
    {
        EnsureUnused(substitute);
        return Update(mainExerciseId, planned => planned with { Substitute = ExerciseTarget.DefaultFor(substitute) });
    }

    public TrainingDay RemoveSubstitute(string mainExerciseId) =>
        Update(mainExerciseId, planned => planned with { Substitute = null });

    public TrainingDay Change(ExerciseTarget target) => this with
    {
        Exercises = [.. Exercises.Select(planned => planned switch
        {
            _ when planned.Main.ExerciseId == target.ExerciseId => planned with { Main = target },
            _ when planned.Substitute?.ExerciseId == target.ExerciseId => planned with { Substitute = target },
            _ => planned,
        })],
    };

    public TrainingDay Remove(string mainExerciseId) => this with
    {
        Exercises = [.. Exercises.Where(planned => planned.Main.ExerciseId != mainExerciseId)],
    };

    private TrainingDay Update(string mainExerciseId, Func<PlannedExercise, PlannedExercise> update) => this with
    {
        Exercises = [.. Exercises.Select(planned =>
            planned.Main.ExerciseId == mainExerciseId ? update(planned) : planned)],
    };

    private void EnsureUnused(Exercise exercise)
    {
        if (Contains(exercise.Id))
        {
            throw new ArgumentException($"Exercise is already planned on this day: {exercise.Id}.", nameof(exercise));
        }
    }
}
