using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Domain.Trainings;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.Trainings;

public sealed class HomePageTests : IDisposable
{
    private static readonly PlannedExercise Press = new(new("press", 3, 10));

    private static readonly TrainingPlan Winter = new(
        "winter",
        "Winter",
        new DateOnly(2027, 1, 1),
        new DateOnly(2027, 3, 1),
        WeeklyGoals.Default,
        ["push", "pull", "full"]);

    private static readonly TrainingDays Days = new(
    [
        new("push", "Push-Day") { Exercises = [Press] },
        new("pull", "Pull-Day") { Exercises = [Press] },
        new("full", "Ganzkörpertag"),
    ]);

    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public HomePageTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<IAppResume>(new FakeAppResume());
        _context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog());
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC010_all_training_days_are_shown_and_the_next_one_is_highlighted()
    {
        var home = await RenderAsync(new(2027, 1, 15), [Winter], new FinishedTraining("winter", "push", new(2027, 1, 14)));

        var days = home.FindAll("[data-testid=day]");
        Assert.Equal(["Pull-Day", "Push-Day", "Ganzkörpertag"], days.Select(day => day.QuerySelector(".day-name")!.TextContent.Trim()));
        var next = Assert.Single(home.FindAll("[data-testid=day][aria-current=true]"));
        Assert.Contains("Pull-Day", next.TextContent);
        Assert.Contains("Als Nächstes", home.Find("#plan-card").TextContent);
    }

    [Fact]
    public async Task AC031_day_without_exercises_is_marked_and_links_to_its_editor()
    {
        var home = await RenderAsync(new(2027, 1, 15), [Winter]);

        var marked = home.FindAll("[data-testid=day]").Where(day => day.TextContent.Contains("noch ohne Übungen"));
        var day = Assert.Single(marked);
        Assert.Contains("Ganzkörpertag", day.TextContent);
        Assert.Equal("trainingstage/full/bearbeiten", day.QuerySelector("a.fill-day")!.GetAttribute("href"));
    }

    [Fact]
    public async Task AC032_without_any_plan_the_app_offers_to_create_one()
    {
        var home = await RenderAsync(new(2027, 1, 15), []);

        Assert.Contains("Noch kein Plan", home.Markup);
        Assert.Equal("plaene/neu", LinkNamed(home, "Plan anlegen"));
    }

    [Fact]
    public async Task AC032_AC033_before_the_next_plan_its_start_is_shown_and_no_training_day()
    {
        var home = await RenderAsync(new(2026, 12, 31), [Winter]);

        Assert.Contains("Plan beginnt am 01.01.2027", home.Markup);
        Assert.Empty(home.FindAll("[data-testid=day]"));
    }

    [Fact]
    public async Task AC033_after_the_last_plan_no_training_day_is_offered()
    {
        var home = await RenderAsync(new(2027, 3, 2), [Winter]);

        Assert.Contains("Kein aktiver Plan", home.Markup);
        Assert.Equal("plaene/neu", LinkNamed(home, "Plan anlegen"));
        Assert.Empty(home.FindAll("[data-testid=day]"));
    }

    private static string? LinkNamed(IRenderedComponent<Home> home, string name) =>
        home.FindAll("a").Single(link => link.TextContent.Trim() == name).GetAttribute("href");

    private async Task<IRenderedComponent<Home>> RenderAsync(
        DateOnly today, TrainingPlan[] plans, params FinishedTraining[] finished)
    {
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(today));
        await _store.SaveAsync(AppData.Empty with { TrainingPlans = new(plans), TrainingDays = Days, FinishedTrainings = finished });
        return _context.Render<Home>();
    }
}
