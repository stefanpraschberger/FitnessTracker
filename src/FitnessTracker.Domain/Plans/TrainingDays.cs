namespace FitnessTracker.Domain.Plans;

public enum DayProblem
{
    None,
    NameMissing,
    DuplicateName,
    DuplicateExercise,
    InvalidTarget,
    InvalidRange,
}

public sealed record TrainingDays(IReadOnlyList<TrainingDay> Days)
{
    public static TrainingDays Empty { get; } = new([]);

    public TrainingDay? Find(string id) => Days.FirstOrDefault(day => day.Id == id);

    public IReadOnlyList<TrainingDay> Containing(string exerciseId) => [.. Days.Where(day => day.Contains(exerciseId))];

    public DayProblem Check(TrainingDay day)
    {
        if (string.IsNullOrWhiteSpace(day.Name))
        {
            return DayProblem.NameMissing;
        }

        if (Days.Any(other => other.Id != day.Id
            && string.Equals(other.Name, day.Name.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            return DayProblem.DuplicateName;
        }

        if (day.Targets().GroupBy(target => target.ExerciseId).Any(group => group.Count() > 1))
        {
            return DayProblem.DuplicateExercise;
        }

        if (day.Targets().Any(target => target.MaxAmount < target.Amount))
        {
            return DayProblem.InvalidRange;
        }

        return day.Targets().Any(target => target.Sets < 1 || target.Amount < 1)
            ? DayProblem.InvalidTarget
            : DayProblem.None;
    }

    public TrainingDays Save(TrainingDay day)
    {
        var problem = Check(day);
        if (problem != DayProblem.None)
        {
            throw new ArgumentException($"Invalid training day: {problem}.", nameof(day));
        }

        return new([.. Days.Where(other => other.Id != day.Id), day with { Name = day.Name.Trim() }]);
    }

    public TrainingDays Remove(string id) => new([.. Days.Where(day => day.Id != id)]);
}
