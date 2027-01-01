namespace FitnessTracker.Domain.Activities;

public sealed record WeekEntry(string Name, int Count, int? Goal);

public static class WeekSummary
{
    public static IReadOnlyList<WeekEntry> For(AppData data, DateOnly today)
    {
        var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        var sunday = monday.AddDays(6);
        bool InWeek(DateOnly date) => monday <= date && date <= sunday;

        var goals = data.TrainingPlans.ActiveOn(today)?.Goals;
        var gym = data.FinishedTrainings.Count(training =>
            InWeek(training.Date) && training.Exercises.Any(exercise => exercise.IsDone));
        return
        [
            new("Gym", gym, goals?.Gym),
            .. data.AllActivityTypes().Select(type => new WeekEntry(
                type.Name,
                data.Activities.Count(activity => activity.TypeId == type.Id && InWeek(activity.Date)),
                goals?.For(type.Id))),
        ];
    }
}
