using FitnessTracker.Domain.Plans;

namespace FitnessTracker.Domain.Activities;

public sealed record WeekEntry(ActivityKind Kind, int Count, int? Goal)
{
    public bool IsReached => Count >= Goal;
}

public sealed record ActivityUnit(ActivityKind Kind, string Id, string Name, DateOnly Date);

public sealed class WeekSummary
{
    private readonly TrainingPlans _plans;
    private readonly DateOnly _today;
    private readonly IReadOnlyList<ActivityKind> _kinds;
    private readonly ILookup<DateOnly, ActivityUnit> _units;

    public WeekSummary(AppData data, DateOnly today)
    {
        _plans = data.TrainingPlans;
        _today = today;
        _kinds = ActivityKind.For(data.OwnActivityTypes);
        var gym = _kinds[0];
        var kindsById = _kinds.ToDictionary(kind => kind.Id);
        _units = data.FinishedTrainings
            .Where(training => training.HasDoneExercise())
            .Select(training => new ActivityUnit(gym, training.Id, training.DayName, training.Date))
            .Concat(data.Activities
                .Where(activity => kindsById.ContainsKey(activity.TypeId))
                .Select(activity => (Activity: activity, Kind: kindsById[activity.TypeId]))
                .Select(entry => new ActivityUnit(entry.Kind, entry.Activity.Id, entry.Kind.Name, entry.Activity.Date)))
            .OrderBy(unit => unit.Kind.Position)
            .ToLookup(unit => unit.Date);
    }

    public Week CurrentWeek => Week.Of(_today);

    public IReadOnlyList<ActivityUnit> UnitsOn(DateOnly date) => [.. _units[date]];

    public IReadOnlyList<WeekEntry> CountsOn(DateOnly date) =>
        [.. _units[date].GroupBy(unit => unit.Kind).Select(units => new WeekEntry(units.Key, units.Count(), null))];

    public IReadOnlyList<WeekEntry> EntriesOf(Week week)
    {
        var goals = PlanFor(week)?.Goals;
        var counts = week.Days.SelectMany(date => _units[date]).CountBy(unit => unit.Kind).ToDictionary();
        return
        [
            .. _kinds
                .Select(kind => new WeekEntry(kind, counts.GetValueOrDefault(kind), GoalFor(goals, kind)))
                .Where(entry => entry.Count > 0 || entry.Goal is not null),
        ];
    }

    public IReadOnlyList<Week> PastWeeks()
    {
        if (_units.Count == 0)
        {
            return [];
        }

        var current = CurrentWeek;
        var count = current.WeeksSince(Week.Of(_units.Min(units => units.Key)));
        return [.. Enumerable.Range(1, Math.Max(count, 0)).Select(offset => current.AddWeeks(-offset))];
    }

    private static int? GoalFor(WeeklyGoals? goals, ActivityKind kind)
    {
        var goal = kind.Id == ActivityKind.GymId ? goals?.Gym : goals?.For(kind.Id);
        return goal > 0 ? goal : null;
    }

    private TrainingPlan? PlanFor(Week week) => _plans.Plans
        .Where(plan => plan.Start <= week.Sunday && plan.Start <= _today && plan.End >= week.Monday)
        .MaxBy(plan => plan.Start);
}
