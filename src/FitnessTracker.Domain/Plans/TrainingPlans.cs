namespace FitnessTracker.Domain.Plans;

public enum PlanProblem
{
    None,
    NameMissing,
    EndBeforeStart,
    Overlap,
    InvalidGoal,
    DayMissing,
    DuplicateDay,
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

        if (plan.DayIds.Count == 0)
        {
            return PlanProblem.DayMissing;
        }

        return plan.DayIds.Distinct().Count() == plan.DayIds.Count ? PlanProblem.None : PlanProblem.DuplicateDay;
    }

    public TrainingPlan? ActiveOn(DateOnly day) =>
        Plans.FirstOrDefault(plan => plan.Start <= day && day <= plan.End);

    public TrainingPlan? NextAfter(DateOnly day) =>
        Plans.Where(plan => plan.Start > day).MinBy(plan => plan.Start);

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
}
