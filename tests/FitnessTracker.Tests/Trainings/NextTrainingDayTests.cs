using FitnessTracker.Domain;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Domain.Trainings;

namespace FitnessTracker.Tests.Trainings;

public class NextTrainingDayTests
{
    private static readonly DateOnly Monday = new(2027, 1, 11);

    private static readonly TrainingPlan Winter = new(
        "winter",
        "Winter",
        new DateOnly(2027, 1, 1),
        new DateOnly(2027, 3, 1),
        WeeklyGoals.Default,
        ["push", "pull", "full", "empty"]);

    private static readonly TrainingPlan Spring = Winter with
    {
        Id = "spring",
        Start = new DateOnly(2027, 4, 1),
        End = new DateOnly(2027, 5, 31),
        DayIds = ["legs"],
    };

    private static readonly TrainingPlans Plans = new([Spring, Winter]);

    private static readonly AppData Data = AppData.Empty with
    {
        TrainingPlans = Plans,
        TrainingDays = new([Day("push"), Day("pull"), Day("full"), Day("legs"), new("empty", "Leer")]),
    };

    [Fact]
    public void AC010_without_finished_training_the_first_day_is_next()
    {
        Assert.Equal("push", Winter.NextDayId([]));
        Assert.Equal("push", Winter.NextDayId([new("spring", "pull", Monday)]));
    }

    [Theory]
    [InlineData("push", "pull")]
    [InlineData("pull", "full")]
    [InlineData("empty", "push")]
    [InlineData("deleted", "push")]
    public void AC010_AC119_day_after_the_last_finished_one_is_next(string finishedDay, string expected)
    {
        Assert.Equal(expected, Winter.NextDayId([new("winter", finishedDay, Monday)]));
    }

    [Fact]
    public void AC010_training_date_decides_and_not_the_time_of_entry()
    {
        var next = Winter.NextDayId([new("winter", "pull", Monday.AddDays(2)), new("winter", "push", Monday)]);

        Assert.Equal("full", next);
    }

    [Fact]
    public void AC010_on_the_same_date_the_later_entry_decides()
    {
        var next = Winter.NextDayId([new("winter", "pull", Monday), new("winter", "push", Monday)]);

        Assert.Equal("pull", next);
    }

    [Fact]
    public void AC010_current_order_of_the_plan_decides()
    {
        var reordered = Winter.MoveDayUp("full");

        Assert.Equal("full", reordered.NextDayId([new("winter", "push", Monday)]));
    }

    [Theory]
    [InlineData("2026-12-31", null, "winter")]
    [InlineData("2027-01-01", "winter", "spring")]
    [InlineData("2027-03-01", "winter", "spring")]
    [InlineData("2027-03-02", null, "spring")]
    [InlineData("2027-06-01", null, null)]
    public void AC010_AC032_plan_is_active_including_its_first_and_last_day(string date, string? active, string? next)
    {
        var day = DateOnly.Parse(date);

        Assert.Equal(active, Plans.ActiveOn(day)?.Id);
        Assert.Equal(next, Plans.NextAfter(day)?.Id);
    }

    [Theory]
    [InlineData("push", "2027-01-15", true)]
    [InlineData("empty", "2027-01-15", false)]
    [InlineData("legs", "2027-01-15", false)]
    [InlineData("missing", "2027-01-15", false)]
    [InlineData("push", "2027-03-02", false)]
    public void AC031_AC033_only_days_with_exercises_of_the_active_plan_can_be_started(
        string dayId, string today, bool expected)
    {
        Assert.Equal(expected, Data.CanStart(dayId, DateOnly.Parse(today)));
    }

    private static TrainingDay Day(string id) => new(id, id)
    {
        Exercises = [new(new("press", 3, 10))],
    };
}
