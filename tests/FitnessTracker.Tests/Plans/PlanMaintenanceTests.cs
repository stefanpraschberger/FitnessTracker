using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Domain.Trainings;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.Plans;

public sealed class PlanMaintenanceTests : IDisposable
{
    private static readonly DateOnly Today = new(2027, 4, 1);

    private static readonly TrainingPlan Autumn = Plan("autumn", "Herbst", new(2026, 10, 1), new(2026, 12, 31));

    private static readonly TrainingPlan Winter = Plan("winter", "Winter", new(2027, 1, 1), new(2027, 3, 1));

    private static readonly TrainingDays Days = new(
    [
        new("push", "Push-Day") { Exercises = [new(new("press", 3, 10), new("dips", 2, 8))] },
        new("pull", "Pull-Day"),
    ]);

    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public PlanMaintenanceTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<IAppResume>(new FakeAppResume());
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(Today));
        _context.Services.AddSingleton<IExerciseCatalog>(
            new InMemoryExerciseCatalog(new Exercise("press", "Schulterdrücken"), new Exercise("dips", "Dips")));
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC005_home_points_to_the_latest_expired_plan()
    {
        await SeedAsync(Winter, Autumn);

        var home = _context.Render<Home>();

        var hint = home.Find("#expired-plan");
        Assert.Contains("Winter", hint.TextContent);
        Assert.Equal(
            ["plaene/winter/verlaengern", "plaene/winter/kopieren"],
            hint.QuerySelectorAll("a").Select(link => link.GetAttribute("href")));
    }

    [Fact]
    public async Task AC005_no_hint_while_a_plan_is_active_or_planned()
    {
        await SeedAsync(Winter, Plan("summer", "Sommer", new(2027, 5, 1), new(2027, 6, 1)));

        Assert.Empty(_context.Render<Home>().FindAll("#expired-plan"));
    }

    [Fact]
    public async Task AC030_extending_asks_only_for_the_end_date()
    {
        await SeedAsync(Winter);
        var page = _context.Render<ExtendPlanPage>(parameters => parameters.Add(p => p.Id, "winter"));
        Assert.Single(page.FindAll("input"));

        page.Find("#extend-end").Change("2027-04-30");
        page.Find("form").Submit();

        var plan = Assert.Single(_store.Data.TrainingPlans.Plans);
        Assert.Equal((Winter.Start, new DateOnly(2027, 4, 30)), (plan.Start, plan.End));
        Assert.Same(Winter.DayIds, plan.DayIds);
    }

    [Fact]
    public async Task AC030_AC003_extending_into_another_plan_is_rejected()
    {
        await SeedAsync(Autumn, Winter);
        var page = _context.Render<ExtendPlanPage>(parameters => parameters.Add(p => p.Id, "autumn"));

        page.Find("#extend-end").Change("2027-01-15");
        page.Find("form").Submit();

        Assert.Contains("überschneidet", page.Find("[role=alert]").TextContent);
        Assert.Equal(Autumn.End, _store.Data.TrainingPlans.Find("autumn")!.End);
    }

    [Fact]
    public async Task AC118_copy_assigns_the_same_days_and_goals_with_a_new_period()
    {
        await SeedAsync(Winter);
        var page = _context.Render<CopyPlanPage>(parameters => parameters.Add(p => p.Id, "winter"));

        page.Find("#copy-name").Change("Frühling");
        page.Find("#copy-start").Change("2027-04-01");
        page.Find("#copy-end").Change("2027-06-30");
        page.Find("form").Submit();

        var copy = _store.Data.TrainingPlans.Plans.Single(plan => plan.Id != "winter");
        Assert.Equal(("Frühling", new DateOnly(2027, 4, 1), new DateOnly(2027, 6, 30)), (copy.Name, copy.Start, copy.End));
        Assert.Equal(Winter.Goals, copy.Goals);
        Assert.Equal(Winter.DayIds, copy.DayIds);
        Assert.Same(Days, _store.Data.TrainingDays);
    }

    [Fact]
    public async Task AC034_deleting_a_plan_after_confirmation_keeps_the_trainings()
    {
        await SeedAsync(Winter);
        var trainings = _store.Data.FinishedTrainings;
        var editor = _context.Render<PlanEditorPage>(parameters => parameters.Add(p => p.Id, "winter"));

        editor.Find("#delete-plan").Click();
        Assert.NotEmpty(_store.Data.TrainingPlans.Plans);
        editor.Find("#delete-plan-confirm").Click();

        Assert.Empty(_store.Data.TrainingPlans.Plans);
        Assert.Same(trainings, _store.Data.FinishedTrainings);
        Assert.Contains("Push-Day", _context.Render<TrainingsPage>().Markup);
    }

    [Fact]
    public async Task AC034_own_exercise_is_deleted_after_confirmation_and_records_keep_its_name()
    {
        await SeedAsync();
        await _store.SaveAsync(_store.Data with { OwnExercises = new([new("own", "Meine Übung")]) });
        var page = _context.Render<ExerciseDetailsPage>(parameters => parameters.Add(p => p.Id, "own"));

        page.Find("#edit-exercise").Click();
        page.Find("#delete-exercise").Click();
        page.Find("#delete-exercise-confirm").Click();

        Assert.Empty(_store.Data.OwnExercises.Exercises);
        Assert.Equal("Schulterdrücken", _store.Data.FinishedTrainings[0].Exercises[0].Name);
    }

    [Fact]
    public async Task AC109_exercise_that_a_training_day_contains_cannot_be_deleted()
    {
        await SeedAsync(Winter);
        await _store.SaveAsync(_store.Data with
        {
            TrainingDays = new([new("legs", "Beintag") { Exercises = [new(new("press", 3, 10), new("own", 3, 10))] }]),
            OwnExercises = new([new("own", "Meine Übung")]),
        });
        var page = _context.Render<ExerciseDetailsPage>(parameters => parameters.Add(p => p.Id, "own"));

        page.Find("#edit-exercise").Click();
        page.Find("#delete-exercise").Click();
        page.Find("#delete-exercise-confirm").Click();

        Assert.Single(_store.Data.OwnExercises.Exercises);
        Assert.Contains("Beintag", page.Find("[role=alert]").TextContent);
    }

    [Fact]
    public async Task AC034_catalog_exercises_cannot_be_deleted()
    {
        await SeedAsync();

        var page = _context.Render<ExerciseDetailsPage>(parameters => parameters.Add(p => p.Id, "press"));

        page.Find("#edit-exercise").Click();
        Assert.Empty(page.FindAll("#delete-exercise"));
    }

    private static TrainingPlan Plan(string id, string name, DateOnly start, DateOnly end) => new(
        id, name, start, end, new(2, 1, 0),
        ["push", "pull"]);

    private Task SeedAsync(params TrainingPlan[] plans) => _store.SaveAsync(AppData.Empty with
    {
        TrainingPlans = new(plans),
        TrainingDays = Days,
        FinishedTrainings =
        [
            new("winter", "push", new(2027, 1, 5))
            {
                DayName = "Push-Day",
                Exercises = [new("press", "Schulterdrücken", CountingMode.Repetitions, [new(10, 20)]) { IsDone = true }],
            },
        ],
    });

    [Theory]
    [InlineData("verlaengern")]
    [InlineData("kopieren")]
    public async Task AC116_expired_plan_without_training_day_is_not_extended_or_copied(string action)
    {
        await SeedAsync(Winter with { DayIds = [] });

        if (action == "verlaengern")
        {
            var page = _context.Render<ExtendPlanPage>(parameters => parameters.Add(p => p.Id, "winter"));
            page.Find("#extend-end").Change("2027-04-30");
            page.Find("form").Submit();
            Assert.Contains("mindestens einen Trainingstag", page.Find("[role=alert]").TextContent);
        }
        else
        {
            var page = _context.Render<CopyPlanPage>(parameters => parameters.Add(p => p.Id, "winter"));
            page.Find("#copy-start").Change("2027-04-01");
            page.Find("#copy-end").Change("2027-06-30");
            page.Find("form").Submit();
            Assert.Contains("mindestens einen Trainingstag", page.Find("[role=alert]").TextContent);
        }

        Assert.Equal(Winter.End, Assert.Single(_store.Data.TrainingPlans.Plans).End);
    }
}
