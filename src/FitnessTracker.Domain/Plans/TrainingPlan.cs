using FitnessTracker.Domain.Trainings;

namespace FitnessTracker.Domain.Plans;

public sealed record TrainingPlan(
    string Id,
    string Name,
    DateOnly Start,
    DateOnly End,
    WeeklyGoals Goals,
    IReadOnlyList<TrainingDay> Days)
{
    public bool Overlaps(TrainingPlan other) => Start <= other.End && other.Start <= End;

    public TrainingDay NextDay(IReadOnlyList<FinishedTraining> finished)
    {
        var lastDayId = finished
            .Where(training => training.PlanId == Id)
            .OrderBy(training => training.Date)
            .LastOrDefault()?.DayId;
        var lastIndex = Days.ToList().FindIndex(day => day.Id == lastDayId);
        return Days[(lastIndex + 1) % Days.Count];
    }

    public TrainingPlan CopyAs(string id, string name, DateOnly start, DateOnly end, Func<string> newDayId) =>
        new(id, name, start, end, Goals, [.. Days.Select(day => day with { Id = newDayId() })]);

    public TrainingPlan MoveDayUp(string dayId) => MoveDay(dayId, -1);

    public TrainingPlan MoveDayDown(string dayId) => MoveDay(dayId, 1);

    public TrainingPlan RenameDay(string dayId, string name) => this with
    {
        Days = [.. Days.Select(day => day.Id == dayId ? day with { Name = name } : day)],
    };

    public TrainingPlan ReplaceDay(TrainingDay changed) => this with
    {
        Days = [.. Days.Select(day => day.Id == changed.Id ? changed : day)],
    };

    public TrainingPlan Trim() => this with
    {
        Name = Name.Trim(),
        Days = [.. Days.Select(day => day with { Name = day.Name.Trim() })],
    };

    private TrainingPlan MoveDay(string dayId, int offset)
    {
        var days = Days.ToList();
        var index = days.FindIndex(day => day.Id == dayId);
        var target = index + offset;
        if (index < 0 || target < 0 || target >= days.Count)
        {
            return this;
        }

        (days[index], days[target]) = (days[target], days[index]);
        return this with { Days = days };
    }
}
