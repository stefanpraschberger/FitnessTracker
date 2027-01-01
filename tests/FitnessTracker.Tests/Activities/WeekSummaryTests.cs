using FitnessTracker.Domain;
using FitnessTracker.Domain.Activities;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Domain.Trainings;

namespace FitnessTracker.Tests.Activities;

public class WeekSummaryTests
{
    private static readonly DateOnly Friday = new(2027, 1, 15);

    private static readonly TrainingPlan Winter = new(
        "winter", "Winter", new(2027, 1, 1), new(2027, 3, 1), WeeklyGoals.Default, ["push"]);

    [Theory]
    [InlineData("2027-01-15", "2027-01-11", 2)]
    [InlineData("2027-01-03", "2026-12-28", 53)]
    [InlineData("2027-01-04", "2027-01-04", 1)]
    public void R202_week_starts_on_monday_and_has_its_iso_number(string date, string monday, int number)
    {
        var week = Week.Of(DateOnly.Parse(date));

        Assert.Equal(DateOnly.Parse(monday), week.Monday);
        Assert.Equal(number, week.Number);
        Assert.Equal(week.Monday.AddDays(6), week.Days.Last());
    }

    [Fact]
    public void R203_kinds_have_unique_short_names()
    {
        var kinds = ActivityKind.For([new("1", "Schwimmen"), new("2", "schlitten"), new("3", "G"), new("4", "Yoga"), new("5", "SC")]);

        Assert.Equal(
            ["G", "H", "M", "L", "B", "S", "Sc", "sch", "G2", "Y", "SC2"],
            kinds.Select(kind => kind.ShortName));
        Assert.Equal(("Gym", "MTB"), (kinds[0].Name, kinds[4].Name));
    }

    [Fact]
    public void R203_short_names_do_not_end_in_a_space_or_split_a_symbol()
    {
        var kinds = ActivityKind.For([new("1", "S Bahn"), new("2", "🏊 See")]);

        Assert.Equal(["S B", "🏊"], kinds.Skip(6).Select(kind => kind.ShortName));
    }

    [Fact]
    public void AC207_day_counts_units_by_kind_and_ignores_trainings_without_a_done_exercise()
    {
        var summary = new WeekSummary(
            AppData.Empty with
            {
                FinishedTrainings = [Training("t1", Friday), Training("t2", Friday, isDone: false)],
                Activities = [new("1", "mobility", Friday), new("2", "hiit", new(2027, 1, 14)), new("3", "mobility", Friday)],
            },
            Friday);

        Assert.Equal([("G", 1), ("M", 2)], summary.CountsOn(Friday).Select(entry => (entry.Kind.ShortName, entry.Count)));
        Assert.Equal(["t1", "1", "3"], summary.UnitsOn(Friday).Select(unit => unit.Id));
    }

    [Fact]
    public void AC208_week_lists_kinds_with_a_goal_or_a_unit()
    {
        var plan = Winter with { Goals = new(3, 0, 3) };
        var summary = Summary(
            [plan],
            [Training("1", new(2027, 1, 11)), Training("2", new(2027, 1, 12)), Training("3", new(2027, 1, 13)), Training("4", Friday)],
            [new("1", "skiing", Friday), new("2", "hiit", Friday), new("3", "hiit", new(2027, 1, 10))]);

        Assert.Equal(
            [("Gym", 4, 3), ("HIIT", 1, null), ("Dehnung/Mobilität", 0, 3), ("Skifahren", 1, (int?)null)],
            Entries(summary, Friday));
        Assert.Equal([true, false, false, false], summary.EntriesOf(Week.Of(Friday)).Select(entry => entry.IsReached));
    }

    [Fact]
    public void AC217_AC224_past_week_uses_the_last_plan_that_was_valid_in_it()
    {
        var first = Winter with { Id = "a", Start = new(2026, 12, 29), End = new(2027, 1, 5), Goals = new(1, 0, 0) };
        var second = Winter with { Id = "b", Start = new(2027, 1, 6), End = new(2027, 1, 7), Goals = new(2, 0, 0) };
        var summary = Summary([second, first], [], [new("1", "hiit", new(2026, 12, 21))]);

        Assert.Equal([("Gym", 0, 2)], Entries(summary, new(2027, 1, 4)));
        Assert.Equal([("Gym", 0, 1)], Entries(summary, new(2026, 12, 28)));
        Assert.Equal([("HIIT", 1, (int?)null)], Entries(summary, new(2026, 12, 21)));
    }

    [Theory]
    [InlineData("2027-01-12", 1)]
    [InlineData("2027-01-13", 1)]
    [InlineData("2027-01-14", 1)]
    [InlineData("2027-01-15", 2)]
    [InlineData("2027-01-17", 2)]
    public void R204_goals_of_a_plan_that_ended_stay_until_sunday_or_the_next_plan(string today, int goal)
    {
        var ending = Winter with { Id = "a", End = new(2027, 1, 13), Goals = new(1, 0, 0) };
        var following = Winter with { Id = "b", Start = new(2027, 1, 15), End = new(2027, 1, 16), Goals = new(2, 0, 0) };
        var data = AppData.Empty with { TrainingPlans = new([ending, following]) };

        Assert.Equal([("Gym", 0, goal)], Entries(new(data, DateOnly.Parse(today)), new(2027, 1, 11)));
    }

    [Fact]
    public void R208_past_weeks_reach_back_to_the_oldest_unit_without_gaps()
    {
        var summary = Summary([], [], [new("1", "hiit", new(2026, 12, 23)), new("2", "hiit", Friday)]);

        Assert.Equal(
            [new DateOnly(2027, 1, 4), new(2026, 12, 28), new(2026, 12, 21)],
            summary.PastWeeks().Select(week => week.Monday));
        Assert.Empty(Summary([Winter], [], [new("1", "hiit", Friday)]).PastWeeks());
    }

    [Theory]
    [InlineData("2027-01-01", 1)]
    [InlineData("2027-01-15", 3)]
    [InlineData("2027-03-01", 10)]
    public void R207_plan_progress_counts_calendar_weeks(string date, int number)
    {
        Assert.Equal((number, 10), (Winter.WeekNumber(DateOnly.Parse(date)), Winter.CountWeeks()));
    }

    private static IEnumerable<(string, int, int?)> Entries(WeekSummary summary, DateOnly date) =>
        summary.EntriesOf(Week.Of(date)).Select(entry => (entry.Kind.Name, entry.Count, entry.Goal));

    private static WeekSummary Summary(TrainingPlan[] plans, FinishedTraining[] trainings, Activity[] activities) =>
        new(AppData.Empty with { TrainingPlans = new(plans), FinishedTrainings = trainings, Activities = activities }, Friday);

    private static FinishedTraining Training(string id, DateOnly date, bool isDone = true) => new("winter", "push", date)
    {
        Id = id,
        DayName = "Push-Day",
        Exercises = [new("press", "Press", default, [new(10, 20)]) { IsDone = isDone }],
    };
}
