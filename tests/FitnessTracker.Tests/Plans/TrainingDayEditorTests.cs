using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.Plans;

public sealed class PlannedExercisesTests : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public PlannedExercisesTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog(
            new Exercise("press", "Shoulder Press") { OriginalName = "Shoulder Press" },
            new Exercise("squat", "Squat") { OriginalName = "Squat" },
            new Exercise("plank", "Plank") { OriginalName = "Plank", CountingMode = CountingMode.Seconds }));
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC001_exercises_with_values_comment_and_substitute_are_saved()
    {
        var page = await RenderPlanAsync();

        Pick(page, "#day-1-add", "press", "Shoulder Press");
        page.Find("#day-1-exercise-1-sets").Change("4");
        page.Find("#day-1-exercise-1-amount").Change("8");
        page.Find("#day-1-exercise-1-comment").Change("langsam");
        Pick(page, "#day-1-exercise-1-add-substitute", "plank", "Plank");
        page.Find("#day-1-exercise-1-substitute-sets").Change("2");
        page.Find("#day-1-exercise-1-substitute-amount").Change("45");
        page.Find("form").Submit();

        Assert.Equal(
            new PlannedExercise(new("press", 4, 8, "langsam"), new("plank", 2, 45)),
            Assert.Single(SavedDay().Exercises));
    }

    [Fact]
    public async Task AC001_AC037_planned_exercises_are_shown_with_repetitions_or_seconds()
    {
        var page = await RenderPlanAsync(
            new(new("press", 4, 8, "langsam"), new("squat", 3, 12)),
            new(new("plank", 3, 45)));

        Assert.Equal(
            ["Shoulder Press: 4 × 8 Wdh.", "Plank: 3 × 45 Sek."],
            page.FindAll("[data-testid=planned]").Select(row => row.TextContent.Trim()));
        Assert.Equal("Ersatz: Squat: 3 × 12 Wdh.", page.Find("[data-testid=substitute]").TextContent.Trim());

        page.FindAll("[data-testid=planned]")[0].Click();

        Assert.Equal("4", page.Find("#day-1-exercise-1-sets").GetAttribute("value"));
        Assert.Equal("8", page.Find("#day-1-exercise-1-amount").GetAttribute("value"));
        Assert.Equal("langsam", page.Find("#day-1-exercise-1-comment").GetAttribute("value"));
        Assert.Equal("3", page.Find("#day-1-exercise-1-substitute-sets").GetAttribute("value"));
    }

    [Theory]
    [InlineData("#day-1-add", "plank", "Plank")]
    [InlineData("#day-1-add", "squat", "Squat")]
    [InlineData("#day-1-exercise-2-add-substitute", "press", "Shoulder Press")]
    public async Task AC036_exercise_already_used_on_the_day_is_rejected_with_the_reason(
        string addButton, string searchText, string name)
    {
        var page = await RenderPlanAsync(new(new("press", 3, 10), new("squat", 3, 10)), new(new("plank", 3, 30)));
        page.FindAll("[data-testid=planned]")[1].Click();

        Pick(page, addButton, searchText, name);

        Assert.Equal(
            $"{name} ist an diesem Trainingstag schon als Haupt- oder Ersatzübung eingetragen.",
            page.Find("[role=alert]").TextContent.Trim());
        Assert.Equal(2, page.FindAll("[data-testid=planned]").Count);
        Assert.Single(page.FindAll("[data-testid=substitute]"));
    }

    [Theory]
    [InlineData("#day-1-exercise-1-sets", "0")]
    [InlineData("#day-1-exercise-1-amount", "2,5")]
    [InlineData("#day-1-exercise-1-amount", "")]
    public async Task AC039_invalid_value_shows_the_reason_and_keeps_the_previous_one(string field, string value)
    {
        var page = await RenderPlanAsync(new PlannedExercise(new("press", 4, 8)));
        page.Find("[data-testid=planned]").Click();

        page.Find(field).Change(value);

        Assert.Equal("Bitte gib eine ganze Zahl ab 1 ein.", page.Find("[role=alert]").TextContent.Trim());
        page.Find("form").Submit();
        Assert.Equal(new PlannedExercise(new("press", 4, 8)), Assert.Single(SavedDay().Exercises));
    }

    [Fact]
    public async Task AC001_exercise_and_substitute_can_be_removed_from_the_day()
    {
        var page = await RenderPlanAsync(new(new("press", 3, 10), new("squat", 3, 10)), new(new("plank", 3, 30)));

        page.FindAll("[data-testid=planned]")[0].Click();
        page.Find("#day-1-exercise-1-remove-substitute").Click();
        Assert.Empty(page.FindAll("[data-testid=substitute]"));
        page.Find("#day-1-exercise-1-remove").Click();
        page.Find("form").Submit();

        Assert.Equal("plank", Assert.Single(SavedDay().Exercises).Main.ExerciseId);
    }

    [Fact]
    public async Task AC001_plans_saved_before_exercises_were_assignable_can_still_be_loaded()
    {
        _context.JSInterop.SetupModule("./_content/FitnessTracker.Storage/document-store.js")
            .Setup<string?>("read", "data")
            .SetResult("""
                {"trainingPlans":{"plans":[{"id":"winter","name":"Winter","start":"2027-01-01","end":"2027-03-01",
                "goals":{"gym":3,"hiit":1,"mobility":3},"days":[{"id":"push","name":"Push-Day"}]}]}}
                """);

        var data = await new IndexedDbAppDataStore(_context.JSInterop.JSRuntime).LoadAsync();

        var day = Assert.Single(Assert.Single(data.TrainingPlans.Plans).Days);
        Assert.Equal("Push-Day", day.Name);
        Assert.Empty(day.Exercises);
    }

    private static void Pick(IRenderedComponent<PlanEditorPage> page, string addButton, string searchText, string name)
    {
        page.Find(addButton).Click();
        page.Find("#day-1-search").Input(searchText);
        page.FindAll("[data-testid=pick]").Single(result => result.TextContent.Trim() == name).Click();
    }

    private async Task<IRenderedComponent<PlanEditorPage>> RenderPlanAsync(params PlannedExercise[] exercises)
    {
        var day = new TrainingDay("push", "Push-Day") { Exercises = exercises };
        var plan = new TrainingPlan("winter", "Winter", new(2027, 1, 1), new(2027, 3, 1), new(3, 1, 3), [day]);
        await _store.SaveAsync(AppData.Empty with { TrainingPlans = new([plan]) });
        return _context.Render<PlanEditorPage>(parameters => parameters.Add(page => page.Id, "winter"));
    }

    private TrainingDay SavedDay() => Assert.Single(Assert.Single(_store.Data.TrainingPlans.Plans).Days);
}
