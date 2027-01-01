using FitnessTracker.Domain.Exercises;

namespace FitnessTracker.Domain.Trainings;

public sealed record TrainingSet(int Amount, decimal? Weight);

public sealed record AmountRange(int Min, int Max);

public sealed record TrainingExercise(
    string ExerciseId,
    string Name,
    CountingMode CountingMode,
    IReadOnlyList<TrainingSet> Sets)
{
    public string? Note { get; init; }

    public AmountRange? Target { get; init; }

    public bool IsDone { get; init; }

    public bool IsSubstitute { get; init; }

    public TrainingExercise? Alternative { get; init; }

    public decimal? TotalWeight => CountingMode == CountingMode.Seconds || Sets.All(set => set.Weight is null)
        ? null
        : Sets.Sum(set => set.Amount * (set.Weight ?? 0));

    public TrainingExercise Switch()
    {
        if (IsDone || Alternative is null)
        {
            throw new InvalidOperationException("This exercise cannot be switched.");
        }

        return Alternative with { Alternative = this with { Alternative = null } };
    }

    public TrainingExercise AddSet() => this with { Sets = [.. Sets, Sets[^1]] };

    public TrainingExercise RemoveSet() => Sets.Count > 1 ? this with { Sets = [.. Sets.Take(Sets.Count - 1)] } : this;

    public TrainingExercise ChangeWeight(int setIndex, decimal? weight) =>
        ChangeOneSet(setIndex, set => set with { Weight = weight });

    public TrainingExercise ChangeAmount(int setIndex, int amount) =>
        ChangeOneSet(setIndex, set => set with { Amount = amount });

    private TrainingExercise ChangeOneSet(int setIndex, Func<TrainingSet, TrainingSet> change) =>
        this with { Sets = [.. Sets.Select((set, index) => index == setIndex ? change(set) : set)] };
}
