using FitnessTracker.Domain.Plans;

namespace FitnessTracker.Tests.Plans;

public class TrainingPlansTests
{
    private static readonly TrainingPlan Winter = new(
        "winter",
        "Winter",
        new DateOnly(2027, 1, 1),
        new DateOnly(2027, 3, 1),
        new WeeklyGoals(3, 1, 3),
        [new("push", "Push-Day"), new("pull", "Pull-Day"), new("full", "Ganzkörpertag")]);

    [Fact]
    public void AC002_default_goals_are_three_gym_one_hiit_three_mobility()
    {
        Assert.Equal(new WeeklyGoals(Gym: 3, Hiit: 1, Mobility: 3), WeeklyGoals.Default);
    }

    [Fact]
    public void AC001_complete_plan_is_saved_unchanged()
    {
        var plans = TrainingPlans.Empty.Save(Winter);

        Assert.Equal(Winter, Assert.Single(plans.Plans));
    }

    [Fact]
    public void AC001_saving_an_existing_plan_replaces_it()
    {
        var plans = TrainingPlans.Empty.Save(Winter).Save(Winter with { Name = "Winter neu" });

        Assert.Equal("Winter neu", Assert.Single(plans.Plans).Name);
    }

    [Fact]
    public void AC001_plan_without_required_values_is_rejected()
    {
        AssertRejected(PlanProblem.NameMissing, Winter with { Name = " " });
        AssertRejected(PlanProblem.DayMissing, Winter with { Days = [] });
        AssertRejected(PlanProblem.DayNameMissing, Winter with { Days = [new("push", " ")] });
    }

    [Fact]
    public void AC002_goals_may_be_zero_but_not_negative()
    {
        Assert.Equal(PlanProblem.None, TrainingPlans.Empty.Check(Winter with { Goals = new(0, 0, 0) }));
        AssertRejected(PlanProblem.InvalidGoal, Winter with { Goals = new(3, -1, 3) });
    }

    [Fact]
    public void AC003_end_before_start_is_rejected_but_a_single_day_is_allowed()
    {
        AssertRejected(PlanProblem.EndBeforeStart, Winter with { End = Winter.Start.AddDays(-1) });
        Assert.Equal(PlanProblem.None, TrainingPlans.Empty.Check(Winter with { End = Winter.Start }));
    }

    [Theory]
    [InlineData("2027-03-01", "2027-04-30")]
    [InlineData("2026-12-01", "2027-01-01")]
    [InlineData("2027-02-01", "2027-02-10")]
    [InlineData("2026-12-01", "2027-04-30")]
    public void AC003_overlapping_period_is_rejected(string start, string end)
    {
        var plans = new TrainingPlans([Winter]);
        var other = Winter with { Id = "other", Start = DateOnly.Parse(start), End = DateOnly.Parse(end) };

        Assert.Equal(PlanProblem.Overlap, plans.Check(other));
        Assert.Equal(Winter, plans.FindOverlapping(other));
        Assert.Throws<ArgumentException>(() => plans.Save(other));
    }

    [Theory]
    [InlineData("2027-03-02", "2027-04-30")]
    [InlineData("2026-12-01", "2026-12-31")]
    public void AC003_adjacent_period_is_allowed(string start, string end)
    {
        var plans = new TrainingPlans([Winter]);
        var other = Winter with { Id = "other", Start = DateOnly.Parse(start), End = DateOnly.Parse(end) };

        Assert.Equal(PlanProblem.None, plans.Check(other));
    }

    [Fact]
    public void AC003_changed_plan_does_not_overlap_itself()
    {
        var plans = new TrainingPlans([Winter]);

        Assert.Equal(PlanProblem.None, plans.Check(Winter with { End = Winter.End.AddDays(7) }));
    }

    [Fact]
    public void AC001_training_days_can_be_reordered()
    {
        Assert.Equal(["pull", "push", "full"], DayIds(Winter.MoveDayUp("pull")));
        Assert.Equal(["push", "full", "pull"], DayIds(Winter.MoveDayDown("pull")));
        Assert.Equal(["push", "pull", "full"], DayIds(Winter.MoveDayUp("push")));
        Assert.Equal(["push", "pull", "full"], DayIds(Winter.MoveDayDown("full")));
    }

    private static IEnumerable<string> DayIds(TrainingPlan plan) => plan.Days.Select(day => day.Id);

    private static void AssertRejected(PlanProblem expected, TrainingPlan plan)
    {
        Assert.Equal(expected, TrainingPlans.Empty.Check(plan));
        Assert.Throws<ArgumentException>(() => TrainingPlans.Empty.Save(plan));
    }
}
