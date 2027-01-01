using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.Plans;

public sealed class TrainingDayEditorTests : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public TrainingDayEditorTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(new DateOnly(2027, 1, 15)));
        _context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog(
            new Exercise("press", "Shoulder Press") { OriginalName = "Shoulder Press" },
            new Exercise("squat", "Squat") { OriginalName = "Squat" },
            new Exercise("plank", "Plank") { OriginalName = "Plank", CountingMode = CountingMode.Seconds }));
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC101_exercises_with_values_and_substitute_are_saved()
    {
        var page = await RenderDayAsync();

        Pick(page, "#add", "press", "Shoulder Press");
        page.Find("#exercise-1-sets").Change("4");
        page.Find("#exercise-1-amount").Change("8");
        Pick(page, "#exercise-1-add-substitute", "plank", "Plank");
        page.Find("#exercise-1-substitute-sets").Change("2");
        page.Find("#exercise-1-substitute-amount").Change("45");
        page.Find("form").Submit();

        Assert.Equal(
            new PlannedExercise(new("press", 4, 8), new("plank", 2, 45)),
            Assert.Single(SavedDay().Exercises));
    }

    [Fact]
    public async Task AC101_AC037_planned_exercises_are_shown_with_repetitions_or_seconds()
    {
        var page = await RenderDayAsync(
            new(new("press", 4, 8), new("squat", 3, 12)),
            new(new("plank", 3, 45)));

        Assert.Equal(
            ["Shoulder Press: 4 × 8 Wdh.", "Plank: 3 × 45 Sek."],
            page.FindAll("[data-testid=planned]").Select(row => row.TextContent.Trim()));
        Assert.Equal("Ersatz: Squat: 3 × 12 Wdh.", page.Find("[data-testid=substitute]").TextContent.Trim());

        page.FindAll("[data-testid=planned]")[0].Click();

        Assert.Equal("4", page.Find("#exercise-1-sets").GetAttribute("value"));
        Assert.Equal("8", page.Find("#exercise-1-amount").GetAttribute("value"));
        Assert.Equal("3", page.Find("#exercise-1-substitute-sets").GetAttribute("value"));
    }

    [Fact]
    public async Task AC140_range_is_saved_shown_and_removed_again()
    {
        var page = await RenderDayAsync(new PlannedExercise(new("press", 3, 10), new("plank", 2, 30)));
        page.Find("[data-testid=planned]").Click();

        page.Find("#exercise-1-max-amount").Change("12");
        page.Find("#exercise-1-substitute-max-amount").Change("45");

        Assert.Equal("Shoulder Press: 3 × 10–12 Wdh.", page.Find("[data-testid=planned]").TextContent.Trim());
        Assert.Equal("Ersatz: Plank: 2 × 30–45 Sek.", page.Find("[data-testid=substitute]").TextContent.Trim());
        page.Find("#exercise-1-substitute-max-amount").Change("");
        page.Find("form").Submit();
        Assert.Equal(
            new PlannedExercise(new("press", 3, 10) { MaxAmount = 12 }, new("plank", 2, 30)),
            Assert.Single(SavedDay().Exercises));
    }

    [Fact]
    public async Task AC141_upper_limit_below_the_lower_one_is_rejected_with_the_reason()
    {
        var page = await RenderDayAsync(new PlannedExercise(new("press", 3, 10)));
        page.Find("[data-testid=planned]").Click();

        page.Find("#exercise-1-max-amount").Change("8");
        page.Find("form").Submit();

        Assert.Contains("Die obere Grenze darf nicht kleiner als die untere sein.", page.Markup);
        Assert.Null(SavedDay().Exercises[0].Main.MaxAmount);
    }

    [Theory]
    [InlineData("#add", "plank", "Plank")]
    [InlineData("#add", "squat", "Squat")]
    [InlineData("#exercise-2-add-substitute", "press", "Shoulder Press")]
    public async Task AC104_exercise_already_used_on_the_day_is_rejected_with_the_reason(
        string addButton, string searchText, string name)
    {
        var page = await RenderDayAsync(new(new("press", 3, 10), new("squat", 3, 10)), new(new("plank", 3, 30)));
        page.FindAll("[data-testid=planned]")[1].Click();

        Pick(page, addButton, searchText, name);

        Assert.Equal(
            $"{name} ist an diesem Trainingstag schon als Haupt- oder Ersatzübung eingetragen.",
            page.Find("[role=alert]").TextContent.Trim());
        Assert.Equal(2, page.FindAll("[data-testid=planned]").Count);
        Assert.Single(page.FindAll("[data-testid=substitute]"));
    }

    [Theory]
    [InlineData("#exercise-1-sets", "0")]
    [InlineData("#exercise-1-amount", "2,5")]
    [InlineData("#exercise-1-amount", "")]
    public async Task AC039_invalid_value_shows_the_reason_and_keeps_the_previous_one(string field, string value)
    {
        var page = await RenderDayAsync(new PlannedExercise(new("press", 4, 8)));
        page.Find("[data-testid=planned]").Click();

        page.Find(field).Change(value);

        Assert.Equal("Bitte gib eine ganze Zahl ab 1 ein.", page.Find("[role=alert]").TextContent.Trim());
        page.Find("form").Submit();
        Assert.Equal(new PlannedExercise(new("press", 4, 8)), Assert.Single(SavedDay().Exercises));
    }

    [Fact]
    public async Task AC101_exercise_and_substitute_can_be_removed_from_the_day()
    {
        var page = await RenderDayAsync(new(new("press", 3, 10), new("squat", 3, 10)), new(new("plank", 3, 30)));

        page.FindAll("[data-testid=planned]")[0].Click();
        page.Find("#exercise-1-remove-substitute").Click();
        Assert.Empty(page.FindAll("[data-testid=substitute]"));
        page.Find("#exercise-1-remove").Click();
        page.Find("form").Submit();

        Assert.Equal("plank", Assert.Single(SavedDay().Exercises).Main.ExerciseId);
    }

    [Fact]
    public void AC101_day_is_created_without_any_plan_and_shows_in_the_list()
    {
        var page = Render();
        page.Find("#day-name").Input(" Push-Day ");
        page.Find("form").Submit();

        Assert.Equal("Push-Day", SavedDay().Name);
        var link = _context.Render<TrainingDaysPage>().Find("[data-testid=training-day] a");
        Assert.Equal("Push-Day", link.TextContent.Trim());
        Assert.Equal($"trainingstage/{SavedDay().Id}", link.GetAttribute("href"));
    }

    [Theory]
    [InlineData(" ", "Bitte gib dem Trainingstag einen Namen.")]
    [InlineData("push-day", "Es gibt schon einen Trainingstag mit diesem Namen.")]
    public async Task AC102_empty_or_taken_name_is_rejected_with_the_reason(string name, string reason)
    {
        await RenderDayAsync();
        var page = Render();

        page.Find("#day-name").Input(name);
        page.Find("form").Submit();

        Assert.Equal(reason, page.Find("[role=alert]").TextContent.Trim());
        Assert.Equal("push", SavedDay().Id);
    }

    [Fact]
    public async Task AC103_exercises_are_moved_and_saved_in_the_new_order()
    {
        var page = await RenderDayAsync(new PlannedExercise(new("press", 3, 10)), new PlannedExercise(new("plank", 3, 30)));

        page.Find("#exercise-2-up").Click();
        page.Find("form").Submit();

        Assert.Equal(["plank", "press"], SavedDay().Exercises.Select(planned => planned.Main.ExerciseId));
    }

    [Fact]
    public async Task AC106_copy_gets_a_free_name_and_is_independent()
    {
        await RenderDayAsync(new PlannedExercise(new("press", 4, 8), new("squat", 3, 12)));
        var page = Render(copyFrom: "push");

        page.Find("#day-name").Input("Push kurz");
        page.Find("form").Submit();

        var copy = _store.Data.TrainingDays.Days.Single(day => day.Id != "push");
        Assert.Equal("Push kurz", copy.Name);
        Assert.Equal(_store.Data.TrainingDays.Find("push")!.Exercises, copy.Exercises);
        var changed = _store.Data.TrainingDays.Save(copy.Remove("press"));
        Assert.Single(changed.Find("push")!.Exercises);
    }

    [Fact]
    public async Task AC107_day_of_running_or_future_plans_is_not_deleted_and_the_plans_are_named()
    {
        var page = await RenderAssignedAsync(
            Plan("expired", new(2026, 1, 1), new(2026, 12, 31)),
            Plan("running", new(2027, 1, 1), new(2027, 1, 15)),
            Plan("future", new(2027, 2, 1), new(2027, 3, 1)));

        page.Find("#delete-day").Click();
        page.Find("#delete-day-confirm").Click();

        var reason = page.Find("[role=alert]").TextContent;
        Assert.Contains("running", reason);
        Assert.Contains("future", reason);
        Assert.DoesNotContain("expired", reason);
        Assert.Equal("push", SavedDay().Id);
    }

    [Fact]
    public async Task AC108_day_of_expired_plans_is_deleted_there_and_trainings_stay()
    {
        var page = await RenderAssignedAsync(Plan("expired", new(2026, 1, 1), new(2026, 12, 31)));
        var before = _store.Data;

        page.Find("#delete-day").Click();
        page.Find("#delete-day-confirm").Click();

        Assert.Empty(_store.Data.TrainingDays.Days);
        Assert.Empty(Assert.Single(_store.Data.TrainingPlans.Plans).DayIds);
        Assert.Same(before.FinishedTrainings, _store.Data.FinishedTrainings);
        Assert.Same(before.RunningTraining, _store.Data.RunningTraining);
    }

    private static TrainingPlan Plan(string name, DateOnly start, DateOnly end) =>
        new(name, name, start, end, WeeklyGoals.Default, ["push"]);

    private async Task<IRenderedComponent<TrainingDayEditorPage>> RenderAssignedAsync(params TrainingPlan[] plans)
    {
        await _store.SaveAsync(AppData.Empty with
        {
            TrainingDays = new([new("push", "Push-Day")]),
            TrainingPlans = new(plans),
            FinishedTrainings = [new("expired", "push", new(2026, 12, 1)) { DayName = "Push-Day" }],
            RunningTraining = new("expired", "push", "Push-Day", new(2026, 12, 31), []),
        });
        return Render("push");
    }

    private static void Pick(IRenderedComponent<TrainingDayEditorPage> page, string addButton, string searchText, string name)
    {
        page.Find(addButton).Click();
        page.Find("#search").Input(searchText);
        page.FindAll("[data-testid=pick]").Single(result => result.TextContent.Trim() == name).Click();
    }

    private async Task<IRenderedComponent<TrainingDayEditorPage>> RenderDayAsync(params PlannedExercise[] exercises)
    {
        var day = new TrainingDay("push", "Push-Day") { Exercises = exercises };
        await _store.SaveAsync(AppData.Empty with { TrainingDays = new([day]) });
        return Render("push");
    }

    private IRenderedComponent<TrainingDayEditorPage> Render(string? id = null, string? copyFrom = null) =>
        _context.Render<TrainingDayEditorPage>(parameters => parameters.Add(p => p.Id, id).Add(p => p.CopyFrom, copyFrom));

    private TrainingDay SavedDay() => Assert.Single(_store.Data.TrainingDays.Days);
}
