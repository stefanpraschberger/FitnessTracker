namespace FitnessTracker.Domain.Plans;

public enum PlanProblem
{
    None,
    NameMissing,
    EndBeforeStart,
    Overlap,
    InvalidGoal,
    DayMissing,
    DayNameMissing,
    DuplicateExercise,
    InvalidTarget,
}

public sealed record TrainingPlans(IReadOnlyList<TrainingPlan> Plans)
{
    public static TrainingPlans Empty { get; } = new([]);

    public PlanProblem Check(TrainingPlan plan)
    {
        if (string.IsNullOrWhiteSpace(plan.Name))
        {
            return PlanProblem.NameMissing;
        }

        if (plan.End < plan.Start)
        {
            return PlanProblem.EndBeforeStart;
        }

        if (FindOverlapping(plan) is not null)
        {
            return PlanProblem.Overlap;
        }

        if (plan.Goals.Gym < 0 || plan.Goals.Hiit < 0 || plan.Goals.Mobility < 0 || plan.Goals.Others.Any(goal => goal.Goal < 0))
        {
            return PlanProblem.InvalidGoal;
        }

        if (plan.Days.Count == 0)
        {
            return PlanProblem.DayMissing;
        }

        if (plan.Days.Any(day => string.IsNullOrWhiteSpace(day.Name)))
        {
            return PlanProblem.DayNameMissing;
        }

        if (plan.Days.Any(HasDuplicateExercise))
        {
            return PlanProblem.DuplicateExercise;
        }

        var hasInvalidTarget = plan.Days
            .SelectMany(day => day.Targets())
            .Any(target => target.Sets < 1 || target.Amount < 1);
        return hasInvalidTarget ? PlanProblem.InvalidTarget : PlanProblem.None;
    }

    public TrainingPlan? ActiveOn(DateOnly day) =>
        Plans.FirstOrDefault(plan => plan.Start <= day && day <= plan.End);

    public TrainingPlan? NextAfter(DateOnly day) =>
        Plans.Where(plan => plan.Start > day).MinBy(plan => plan.Start);

    public bool CanStart(string dayId, DateOnly today) =>
        ActiveOn(today)?.Days.Any(day => day.Id == dayId && day.Exercises.Count > 0) ?? false;

    public TrainingPlan? LatestExpired(DateOnly today) =>
        ActiveOn(today) is null && NextAfter(today) is null ? Plans.MaxBy(plan => plan.End) : null;

    public TrainingPlan? Find(string id) => Plans.FirstOrDefault(plan => plan.Id == id);

    public TrainingPlan? FindOverlapping(TrainingPlan plan) =>
        Plans.FirstOrDefault(other => other.Id != plan.Id && other.Overlaps(plan));

    public TrainingPlans Save(TrainingPlan plan)
    {
        var problem = Check(plan);
        if (problem != PlanProblem.None)
        {
            throw new ArgumentException($"Invalid training plan: {problem}.", nameof(plan));
        }

        return new([.. Plans.Where(other => other.Id != plan.Id), plan]);
    }

    private static bool HasDuplicateExercise(TrainingDay day) =>
        day.Targets().GroupBy(target => target.ExerciseId).Any(group => group.Count() > 1);
}
