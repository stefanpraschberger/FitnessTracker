using FitnessTracker.Domain.Activities;
using FitnessTracker.Domain.Trainings;

namespace FitnessTracker.Domain.Plans;

public sealed record TrainingPlan(
    string Id,
    string Name,
    DateOnly Start,
    DateOnly End,
    WeeklyGoals Goals,
    IReadOnlyList<string> DayIds)
{
    public bool Overlaps(TrainingPlan other) => Start <= other.End && other.Start <= End;

    public string? NextDayId(IReadOnlyList<FinishedTraining> finished)
    {
        if (DayIds.Count == 0)
        {
            return null;
        }

        var lastDayId = finished
            .Where(training => training.PlanId == Id)
            .OrderBy(training => training.Date)
            .LastOrDefault()?.DayId;
        var lastIndex = DayIds.ToList().FindIndex(dayId => dayId == lastDayId);
        return DayIds[(lastIndex + 1) % DayIds.Count];
    }

    public int WeekNumber(DateOnly date) => Week.Of(date).WeeksSince(Week.Of(Start)) + 1;

    public int CountWeeks() => WeekNumber(End);

    public TrainingPlan CopyAs(string id, string name, DateOnly start, DateOnly end) =>
        this with { Id = id, Name = name, Start = start, End = end };

    public TrainingPlan AddDay(string dayId) =>
        DayIds.Contains(dayId) ? this : this with { DayIds = [.. DayIds, dayId] };

    public TrainingPlan RemoveDay(string dayId) => this with { DayIds = [.. DayIds.Where(id => id != dayId)] };

    public TrainingPlan MoveDayUp(string dayId) => MoveDay(dayId, -1);

    public TrainingPlan MoveDayDown(string dayId) => MoveDay(dayId, 1);

    private TrainingPlan MoveDay(string dayId, int offset)
    {
        var dayIds = DayIds.ToList();
        var index = dayIds.IndexOf(dayId);
        var target = index + offset;
        if (index < 0 || target < 0 || target >= dayIds.Count)
        {
            return this;
        }

        (dayIds[index], dayIds[target]) = (dayIds[target], dayIds[index]);
        return this with { DayIds = dayIds };
    }
}
