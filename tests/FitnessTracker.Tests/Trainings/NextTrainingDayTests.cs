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
        [Day("push"), Day("pull"), Day("full"), new TrainingDay("empty", "Leer")]);

    private static readonly TrainingPlan Spring = Winter with
    {
        Id = "spring",
        Start = new DateOnly(2027, 4, 1),
        End = new DateOnly(2027, 5, 31),
        Days = [Day("legs")],
    };

    private static readonly TrainingPlans Plans = new([Spring, Winter]);

    [Fact]
    public void AC010_without_finished_training_the_first_day_is_next()
    {
        Assert.Equal("push", Winter.NextDay([]).Id);
        Assert.Equal("push", Winter.NextDay([new("spring", "pull", Monday)]).Id);
    }

    [Theory]
    [InlineData("push", "pull")]
    [InlineData("pull", "full")]
    [InlineData("empty", "push")]
    [InlineData("deleted", "push")]
    public void AC010_day_after_the_last_finished_one_is_next(string finishedDay, string expected)
    {
        Assert.Equal(expected, Winter.NextDay([new("winter", finishedDay, Monday)]).Id);
    }

    [Fact]
    public void AC010_training_date_decides_and_not_the_time_of_entry()
    {
        var next = Winter.NextDay([new("winter", "pull", Monday.AddDays(2)), new("winter", "push", Monday)]);

        Assert.Equal("full", next.Id);
    }

    [Fact]
    public void AC010_on_the_same_date_the_later_entry_decides()
    {
        var next = Winter.NextDay([new("winter", "pull", Monday), new("winter", "push", Monday)]);

        Assert.Equal("pull", next.Id);
    }

    [Fact]
    public void AC010_current_order_of_the_plan_decides()
    {
        var reordered = Winter.MoveDayUp("full");

        Assert.Equal("full", reordered.NextDay([new("winter", "push", Monday)]).Id);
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
        Assert.Equal(expected, Plans.CanStart(dayId, DateOnly.Parse(today)));
    }

    private static TrainingDay Day(string id) => new(id, id)
    {
        Exercises = [new(new("press", 3, 10))],
    };
}
