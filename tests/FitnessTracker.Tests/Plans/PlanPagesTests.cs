using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Storage;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.Plans;

public sealed class PlanPagesTests : IDisposable
{
    private static readonly TrainingPlan Winter = new(
        "winter",
        "Winter",
        new DateOnly(2027, 1, 1),
        new DateOnly(2027, 3, 1),
        new WeeklyGoals(4, 2, 5),
        [new("push", "Push-Day"), new("pull", "Pull-Day")]);

    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public PlanPagesTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog());
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public void AC002_new_plan_offers_the_default_goals()
    {
        var page = _context.Render<PlanEditorPage>();

        Assert.Equal("3", ValueOf(page, "#goal-gym"));
        Assert.Equal("1", ValueOf(page, "#goal-hiit"));
        Assert.Equal("3", ValueOf(page, "#goal-mobility"));
    }

    [Fact]
    public void AC001_AC002_new_plan_is_saved_with_all_values()
    {
        var page = _context.Render<PlanEditorPage>();

        Fill(page, "Frühjahr", "2027-03-02", "2027-05-31");
        page.Find("#goal-hiit").Change("2");
        page.Find("#day-1").Input("Push-Day");
        page.Find("#add-day").Click();
        page.Find("#day-2").Input("Pull-Day");
        page.Find("form").Submit();

        var plan = Assert.Single(_store.Data.TrainingPlans.Plans);
        Assert.Equal("Frühjahr", plan.Name);
        Assert.Equal(new DateOnly(2027, 3, 2), plan.Start);
        Assert.Equal(new DateOnly(2027, 5, 31), plan.End);
        Assert.Equal(new WeeklyGoals(3, 2, 3), plan.Goals);
        Assert.Equal(["Push-Day", "Pull-Day"], plan.Days.Select(day => day.Name));
        Assert.Equal(2, plan.Days.Select(day => day.Id).Distinct().Count());
        Assert.EndsWith("/plaene", _context.Services.GetRequiredService<NavigationManager>().Uri);
    }

    [Fact]
    public async Task AC001_saved_plan_is_shown_unchanged()
    {
        await StoreAsync(Winter);

        var page = RenderWinter();

        Assert.Equal("Winter", ValueOf(page, "#plan-name"));
        Assert.Equal("2027-01-01", ValueOf(page, "#plan-start"));
        Assert.Equal("2027-03-01", ValueOf(page, "#plan-end"));
        Assert.Equal("4", ValueOf(page, "#goal-gym"));
        Assert.Equal("2", ValueOf(page, "#goal-hiit"));
        Assert.Equal("5", ValueOf(page, "#goal-mobility"));
        Assert.Equal("Push-Day", ValueOf(page, "#day-1"));
        Assert.Equal("Pull-Day", ValueOf(page, "#day-2"));
    }

    [Fact]
    public async Task AC001_reordered_training_days_are_saved_and_keep_their_identity()
    {
        await StoreAsync(Winter);
        var page = RenderWinter();

        page.Find("button[aria-label='Trainingstag 2 nach oben']").Click();
        page.Find("form").Submit();

        Assert.Equal(
            [new TrainingDay("pull", "Pull-Day"), new TrainingDay("push", "Push-Day")],
            Assert.Single(_store.Data.TrainingPlans.Plans).Days);
    }

    [Fact]
    public async Task AC001_only_days_that_were_never_saved_can_be_removed_here()
    {
        await StoreAsync(Winter);
        var page = RenderWinter();
        page.Find("#add-day").Click();

        page.Find("button[aria-label='Trainingstag 3 entfernen']").Click();

        Assert.Empty(page.FindAll("#day-3"));
        Assert.Empty(page.FindAll("button[aria-label$='entfernen']"));
    }

    [Fact]
    public async Task AC003_overlap_is_rejected_and_names_the_other_plan()
    {
        await StoreAsync(Winter);
        var page = _context.Render<PlanEditorPage>();

        Fill(page, "Frühjahr", "2027-03-01", "2027-05-31");
        page.Find("#day-1").Input("Push-Day");
        page.Find("form").Submit();

        var reason = page.Find("[role=alert]").TextContent;
        Assert.Contains("überschneidet", reason);
        Assert.Contains("Winter", reason);
        Assert.Equal("Frühjahr", ValueOf(page, "#plan-name"));
        Assert.Equal("Winter", Assert.Single(_store.Data.TrainingPlans.Plans).Name);
    }

    [Theory]
    [InlineData("Plan", "2027-03-02", "2027-03-01", "Tag", "Das Enddatum liegt vor dem Startdatum.")]
    [InlineData("Plan", "", "2027-03-01", "Tag", "Bitte gib Start- und Enddatum an.")]
    [InlineData(" ", "2027-03-01", "2027-03-02", "Tag", "Bitte gib dem Plan einen Namen.")]
    [InlineData("Plan", "2027-03-01", "2027-03-02", " ", "Bitte gib jedem Trainingstag einen Namen.")]
    public void AC001_AC003_incomplete_plan_shows_the_reason_and_saves_nothing(
        string name, string start, string end, string day, string reason)
    {
        var page = _context.Render<PlanEditorPage>();

        Fill(page, name, start, end);
        page.Find("#day-1").Input(day);
        page.Find("form").Submit();

        Assert.Equal(reason, page.Find("[role=alert]").TextContent.Trim());
        Assert.Empty(_store.Data.TrainingPlans.Plans);
    }

    [Fact]
    public void Unknown_plan_is_reported()
    {
        var page = _context.Render<PlanEditorPage>(parameters => parameters.Add(page => page.Id, "missing"));

        Assert.Equal("Diesen Plan gibt es nicht.", page.Find("[role=alert]").TextContent.Trim());
    }

    [Fact]
    public async Task AC001_plans_are_listed_by_start_date_and_link_to_the_editor()
    {
        await StoreAsync(
            Winter,
            Winter with { Id = "autumn", Name = "Herbst", Start = new(2026, 9, 1), End = new(2026, 12, 31) });

        var page = _context.Render<PlansPage>();

        var links = page.FindAll("[data-testid=plan] a");
        Assert.Equal(["Herbst", "Winter"], links.Select(link => link.TextContent.Trim()));
        Assert.Equal(["plaene/autumn", "plaene/winter"], links.Select(link => link.GetAttribute("href")));
    }

    [Fact]
    public async Task AC001_data_saved_before_plans_existed_can_still_be_loaded()
    {
        _context.JSInterop.SetupModule("./_content/FitnessTracker.Storage/document-store.js")
            .Setup<string?>("read", "data")
            .SetResult("""{"ownExercises":{"exercises":[{"id":"own","name":"Wandsitz","countingMode":"Seconds"}]}}""");

        var data = await new IndexedDbAppDataStore(_context.JSInterop.JSRuntime).LoadAsync();

        Assert.Equal("Wandsitz", Assert.Single(data.OwnExercises.Exercises).Name);
        Assert.Empty(data.TrainingPlans.Plans);
    }

    private static string? ValueOf(IRenderedComponent<PlanEditorPage> page, string selector) =>
        page.Find(selector).GetAttribute("value");

    private static void Fill(IRenderedComponent<PlanEditorPage> page, string name, string start, string end)
    {
        page.Find("#plan-name").Input(name);
        page.Find("#plan-start").Change(start);
        page.Find("#plan-end").Change(end);
    }

    private IRenderedComponent<PlanEditorPage> RenderWinter() =>
        _context.Render<PlanEditorPage>(parameters => parameters.Add(page => page.Id, Winter.Id));

    private Task StoreAsync(params TrainingPlan[] plans) =>
        _store.SaveAsync(AppData.Empty with { TrainingPlans = new(plans) });
}
