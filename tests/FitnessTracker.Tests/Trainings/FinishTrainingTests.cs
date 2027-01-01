using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Domain.Trainings;
using FitnessTracker.Storage;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.Trainings;

public sealed class FinishTrainingTests : IDisposable
{
    private static readonly DateOnly Today = new(2027, 1, 15);

    private static readonly TrainingExercise Press = new("press", "Schulterdrücken", CountingMode.Repetitions, [new(10, 20)]);

    private static readonly TrainingExercise Squat = new("squat", "Kniebeuge", CountingMode.Repetitions, [new(10, 60)]);

    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public FinishTrainingTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(Today));
        _context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog());
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC044_failed_save_is_reported_keeps_the_input_and_can_be_retried()
    {
        var page = await RenderAsync(Press);
        _store.FailsOnSave = true;

        page.Find("#exercise-1-weight-1").Change("25");

        Assert.Contains("nicht gespeichert", page.Find("#save-error").TextContent);
        Assert.Equal("25", page.Find("#exercise-1-weight-1").GetAttribute("value"));
        _store.FailsOnSave = false;
        page.Find("#save-retry").Click();
        Assert.Empty(page.FindAll("#save-error"));
        Assert.Equal(25, _store.Data.RunningTraining!.Exercises[0].Sets[0].Weight);
    }

    [Fact]
    public async Task AC016_every_input_is_still_there_after_opening_the_training_again()
    {
        var first = await RenderAsync(Press);
        first.Find("#exercise-1-weight-1").Change("27,5");
        first.Find("#exercise-1-done").Click();

        var second = _context.Render<TrainingPage>();

        Assert.Equal("27,5", second.Find("#exercise-1-weight-1").GetAttribute("value"));
        Assert.Equal("true", second.Find("#exercise-1-done").GetAttribute("aria-pressed"));
    }

    [Fact]
    public async Task AC018_finishing_stores_the_training_with_not_done_exercises_marked()
    {
        var page = await RenderAsync(Press, Squat);
        page.Find("#exercise-1-done").Click();

        page.Find("#finish").Click();

        Assert.Null(_store.Data.RunningTraining);
        var finished = Assert.Single(_store.Data.FinishedTrainings);
        Assert.Equal(("winter", "push", "Push-Day", Today), (finished.PlanId, finished.DayId, finished.DayName, finished.Date));
        Assert.Equal([true, false], finished.Exercises.Select(exercise => exercise.IsDone));
        Assert.Null(new TrainingHistory(_store.Data.FinishedTrainings).LastDone("squat"));
        Assert.EndsWith("/", _context.Services.GetRequiredService<NavigationManager>().Uri);
    }

    [Fact]
    public async Task AC044_failed_finish_keeps_the_training_and_can_be_retried()
    {
        var page = await RenderAsync(Press);
        page.Find("#exercise-1-done").Click();
        _store.FailsOnSave = true;

        page.Find("#finish").Click();

        Assert.NotEmpty(page.FindAll("[data-testid=exercise]"));
        _store.FailsOnSave = false;
        page.Find("#save-retry").Click();
        Assert.Single(_store.Data.FinishedTrainings);
    }

    [Fact]
    public async Task AC046_training_without_done_exercise_is_not_stored()
    {
        var page = await RenderAsync(Press);

        page.Find("#finish").Click();

        Assert.Null(_store.Data.RunningTraining);
        Assert.Empty(_store.Data.FinishedTrainings);
    }

    [Fact]
    public async Task AC045_discarding_without_done_exercise_needs_no_confirmation()
    {
        var page = await RenderAsync(Press);

        page.Find("#discard").Click();

        Assert.Null(_store.Data.RunningTraining);
        Assert.Empty(_store.Data.FinishedTrainings);
    }

    [Fact]
    public async Task AC045_discarding_with_done_exercises_asks_first()
    {
        var page = await RenderAsync(Press);
        page.Find("#exercise-1-done").Click();

        page.Find("#discard").Click();
        Assert.NotNull(_store.Data.RunningTraining);
        page.Find("#discard-cancel").Click();
        page.Find("#discard").Click();
        page.Find("#discard-confirm").Click();

        Assert.Null(_store.Data.RunningTraining);
        Assert.Empty(_store.Data.FinishedTrainings);
    }

    [Fact]
    public void AC010_finished_training_moves_the_highlight_to_the_following_day()
    {
        var data = AppData.Empty with
        {
            RunningTraining = new("winter", "push", "Push-Day", Today, [Press with { IsDone = true }]),
        };
        var plan = new TrainingPlan(
            "winter", "Winter", new(2027, 1, 1), new(2027, 3, 1), WeeklyGoals.Default,
            [new("push", "Push-Day"), new("pull", "Pull-Day")]);

        Assert.Equal("pull", plan.NextDay(data.FinishTraining().FinishedTrainings).Id);
    }

    private async Task<IRenderedComponent<TrainingPage>> RenderAsync(params TrainingExercise[] exercises)
    {
        await _store.SaveAsync(AppData.Empty with
        {
            RunningTraining = new("winter", "push", "Push-Day", Today, exercises),
        });
        return _context.Render<TrainingPage>();
    }
}
