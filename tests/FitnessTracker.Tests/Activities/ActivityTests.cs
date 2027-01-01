using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Activities;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Domain.Trainings;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.Activities;

public sealed class ActivityTests : IDisposable
{
    private static readonly DateOnly Friday = new(2027, 1, 15);

    private static readonly TrainingPlan Winter = new(
        "winter", "Winter", new(2027, 1, 13), new(2027, 3, 1), WeeklyGoals.Default, [new("push", "Push-Day")]);

    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public ActivityTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(Friday));
        _context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog());
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC021_one_tap_stores_the_activity_for_today()
    {
        var home = await RenderHomeAsync(AppData.Empty);

        home.Find("#activity-skiing").Click();

        var activity = Assert.Single(_store.Data.Activities);
        Assert.Equal(("skiing", Friday), (activity.TypeId, activity.Date));
    }

    [Fact]
    public async Task AC021_an_earlier_date_is_allowed_and_a_later_one_rejected()
    {
        var home = await RenderHomeAsync(AppData.Empty);

        home.Find("#activity-date").Change("2027-01-12");
        home.Find("#activity-hiit").Click();
        home.Find("#activity-date").Change("2027-01-16");
        home.Find("#activity-hiit").Click();

        Assert.Equal(new DateOnly(2027, 1, 12), Assert.Single(_store.Data.Activities).Date);
        Assert.Contains("Zukunft", home.Find("[role=alert]").TextContent);
    }

    [Fact]
    public async Task AC021_the_five_predefined_types_are_offered()
    {
        var home = await RenderHomeAsync(AppData.Empty);

        Assert.Equal(
            ["HIIT", "Dehnung/Mobilität", "Laufen", "MTB", "Skifahren"],
            home.FindAll("[data-testid=activity-type]").Select(button => button.TextContent.Trim()));
    }

    [Fact]
    public async Task AC022_AC023_week_shows_actual_and_target_also_above_the_target()
    {
        var done = new TrainingExercise("press", "Schulterdrücken", default, [new(10, 20)]) { IsDone = true };
        var trainings = new[] { 11, 12, 13, 15 }
            .Select(day => new FinishedTraining("winter", "push", new(2027, 1, day)) { Exercises = [done] });
        var home = await RenderHomeAsync(AppData.Empty with
        {
            TrainingPlans = new([Winter]),
            FinishedTrainings =
            [
                .. trainings,
                new("winter", "push", new(2027, 1, 10)) { Exercises = [done] },
                new("winter", "push", new(2027, 1, 14)) { Exercises = [done with { IsDone = false }] },
            ],
            Activities =
            [
                new("1", "skiing", new(2027, 1, 11)),
                new("2", "mobility", Friday),
                new("3", "mobility", Friday),
                new("4", "hiit", new(2027, 1, 18)),
            ],
        });

        Assert.Equal(
            ["Gym 4/3", "HIIT 0/1", "Dehnung/Mobilität 2/3", "Laufen 0", "MTB 0", "Skifahren 1"],
            Week(home));
    }

    [Fact]
    public async Task AC033_without_active_plan_counts_are_shown_without_target()
    {
        var home = await RenderHomeAsync(AppData.Empty with { Activities = [new("1", "hiit", Friday)] });

        Assert.Equal(["Gym 0", "HIIT 1", "Dehnung/Mobilität 0", "Laufen 0", "MTB 0", "Skifahren 0"], Week(home));
    }

    [Fact]
    public async Task AC024_deleting_an_activity_adjusts_the_week()
    {
        await _store.SaveAsync(AppData.Empty with { Activities = [new("1", "hiit", Friday)] });
        var page = _context.Render<ActivitiesPage>();

        page.Find("#delete-activity-1").Click();

        Assert.Empty(_store.Data.Activities);
        Assert.Contains(new WeekEntry("HIIT", 0, null), WeekSummary.For(_store.Data, Friday));
    }

    [Fact]
    public async Task AC051_own_type_is_offered_like_the_predefined_ones_and_can_have_a_goal()
    {
        var page = _context.Render<ActivitiesPage>();

        page.Find("#type-name").Input("Schwimmen");
        page.Find("#type-form").Submit();

        var type = Assert.Single(_store.Data.OwnActivityTypes);
        var home = _context.Render<Home>();
        home.Find($"#activity-{type.Id}").Click();
        Assert.Equal(type.Id, Assert.Single(_store.Data.Activities).TypeId);

        await _store.SaveAsync(_store.Data with { TrainingPlans = new([Winter]) });
        var editor = _context.Render<PlanEditorPage>(parameters => parameters.Add(p => p.Id, "winter"));
        editor.Find($"#goal-{type.Id}").Change("2");
        editor.Find("form").Submit();

        Assert.Contains(new WeekEntry("Schwimmen", 1, 2), WeekSummary.For(_store.Data, Friday));
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("hiit")]
    public void AC051_own_type_needs_a_new_name(string name)
    {
        var page = _context.Render<ActivitiesPage>();

        page.Find("#type-name").Input(name);
        page.Find("#type-form").Submit();

        Assert.Empty(_store.Data.OwnActivityTypes);
        Assert.NotEmpty(page.FindAll("[role=alert]"));
    }

    private static IEnumerable<string> Week(IRenderedComponent<Home> home) =>
        home.FindAll("[data-testid=week-entry]").Select(entry => entry.TextContent.Trim());

    private async Task<IRenderedComponent<Home>> RenderHomeAsync(AppData data)
    {
        await _store.SaveAsync(data);
        return _context.Render<Home>();
    }
}
