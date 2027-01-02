using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Trainings;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.Trainings;

public sealed class WorksheetPageTests : IDisposable
{
    private static readonly TrainingExercise Press = new(
        "press", "Schulterdrücken", CountingMode.Repetitions, [new(10, 20), new(10, 22.5m), new(10, 25)]);

    private static readonly TrainingExercise Plank = new("plank", "Plank", CountingMode.Seconds, [new(45, null)]);

    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public WorksheetPageTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(new DateOnly(2027, 1, 15)));
        _context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog(
            new Exercise("press", "Schulterdrücken") { Description = "Press the dumbbells up." },
            new Exercise("plank", "Plank") { CountingMode = CountingMode.Seconds }));
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC012_one_tap_saves_all_prefilled_values_as_done_even_without_weight()
    {
        var page = await RenderAsync();

        page.Find("#exercise-1-done").Click();
        page.Find("#exercise-2-done").Click();

        Assert.Equal([Press.Sets, Plank.Sets], Saved().Select(exercise => exercise.Sets));
        Assert.All(Saved(), exercise => Assert.True(exercise.IsDone));
        Assert.Equal("true", page.Find("#exercise-1-done").GetAttribute("aria-pressed"));
    }

    [Fact]
    public async Task AC040_second_tap_takes_done_back()
    {
        var page = await RenderAsync();

        page.Find("#exercise-1-done").Click();
        page.Find("#exercise-1-done").Click();

        Assert.False(Saved()[0].IsDone);
        Assert.Equal("false", page.Find("#exercise-1-done").GetAttribute("aria-pressed"));
    }

    [Fact]
    public async Task AC013_AC040_sets_and_weights_change_directly_in_the_row_and_keep_done()
    {
        var page = await RenderAsync();
        page.Find("#exercise-1-done").Click();

        page.Find("#exercise-1-weight-2").Change("24,5");
        page.Find("#exercise-1-add-set").Click();

        Assert.Equal([new(10, 20), new(10, 24.5m), new(10, 25), new(10, 25)], Saved()[0].Sets);
        Assert.True(Saved()[0].IsDone);
        Assert.Equal("24,5", page.Find("#exercise-1-weight-2").GetAttribute("value"));
        page.Find("#exercise-1-remove-set").Click();
        Assert.Equal(3, Saved()[0].Sets.Count);
    }

    [Fact]
    public async Task AC013_a_single_set_cannot_be_removed()
    {
        var page = await RenderAsync();

        Assert.True(page.Find("#exercise-2-remove-set").HasAttribute("disabled"));
        Assert.False(page.Find("#exercise-1-remove-set").HasAttribute("disabled"));
    }

    [Fact]
    public async Task AC014_tap_on_the_exercise_opens_amounts_note_and_description()
    {
        var page = await RenderAsync();
        Assert.DoesNotContain("Press the dumbbells up.", page.Markup);

        page.Find("#exercise-1-open").Click();
        page.Find("#exercise-1-amount-3").Change("7");
        page.Find("#exercise-1-note").Change("rechte Schulter zieht");

        Assert.Equal([10, 10, 7], Saved()[0].Sets.Select(set => set.Amount));
        Assert.Equal("rechte Schulter zieht", Saved()[0].Note);
        Assert.Contains("Press the dumbbells up.", page.Markup);
    }

    [Fact]
    public async Task AC143_range_of_the_training_day_is_shown_in_the_row()
    {
        var page = await RenderAsync();
        Assert.Empty(page.FindAll("[data-testid=target]"));

        await _store.SaveAsync(_store.Data with
        {
            RunningTraining = _store.Data.RunningTraining! with
            {
                Exercises = [Press with { Target = new(10, 12) }, Plank with { Target = new(45, 45) }],
            },
        });
        var changed = _context.Render<TrainingPage>();

        Assert.Equal("Soll: 10–12 Wdh.", Assert.Single(changed.FindAll("[data-testid=target]")).TextContent.Trim());
    }

    [Fact]
    public async Task AC310_AC311_repetitions_change_by_one_without_opening_the_row()
    {
        var page = await RenderAsync();

        page.Find("#exercise-1-amount-2-plus").Click();
        page.Find("#exercise-1-amount-3-minus").Click();
        page.Find("#exercise-2-amount-1-plus").Click();

        Assert.Equal([10, 11, 9], Saved()[0].Sets.Select(set => set.Amount));
        Assert.Equal([20, 22.5m, 25], Saved()[0].Sets.Select(set => set.Weight));
        Assert.Equal(46, Saved()[1].Sets[0].Amount);
        page.Find("#exercise-1-amount-1").Change("1");
        Assert.True(page.Find("#exercise-1-amount-1-minus").HasAttribute("disabled"));
    }

    [Theory]
    [InlineData("7")]
    [InlineData("15")]
    public async Task AC312_repetitions_outside_the_range_are_kept(string amount)
    {
        await _store.SaveAsync(AppData.Empty with
        {
            RunningTraining = new("winter", "push", "Push-Day", new(2027, 1, 15), [Press with { Target = new(10, 12) }]),
        });
        var page = _context.Render<TrainingPage>();

        page.Find("#exercise-1-amount-1").Change(amount);

        Assert.Equal(int.Parse(amount), Saved()[0].Sets[0].Amount);
    }

    [Fact]
    public async Task AC316_failed_save_is_reported_and_can_be_repeated()
    {
        var page = await RenderAsync();
        _store.FailsOnSave = true;

        page.Find("#exercise-1-amount-1-plus").Click();
        Assert.Equal("11", page.Find("#exercise-1-amount-1").GetAttribute("value"));
        _store.FailsOnSave = false;
        page.Find("#save-retry").Click();

        Assert.Equal(11, Saved()[0].Sets[0].Amount);
    }

    [Theory]
    [InlineData("#exercise-1-weight-1", "-5", "Bitte gib ein Gewicht ab 0 ein, z. B. 22,5, oder lass das Feld leer.")]
    [InlineData("#exercise-1-weight-1", "abc", "Bitte gib ein Gewicht ab 0 ein, z. B. 22,5, oder lass das Feld leer.")]
    [InlineData("#exercise-1-amount-1", "0", "Bitte gib eine ganze Zahl ab 1 ein.")]
    public async Task AC039_invalid_value_shows_the_reason_and_keeps_the_previous_one(
        string field, string value, string reason)
    {
        var page = await RenderAsync();
        page.Find("#exercise-1-open").Click();

        page.Find(field).Change(value);

        Assert.Equal(reason, page.Find("[role=alert]").TextContent.Trim());
        Assert.Equal(Press.Sets, Saved()[0].Sets);
        page.Find("#exercise-1-add-set").Click();
        Assert.Empty(page.FindAll("[role=alert]"));
    }

    private IReadOnlyList<TrainingExercise> Saved() => _store.Data.RunningTraining!.Exercises;

    private async Task<IRenderedComponent<TrainingPage>> RenderAsync()
    {
        await _store.SaveAsync(AppData.Empty with
        {
            RunningTraining = new("winter", "push", "Push-Day", new(2027, 1, 15), [Press, Plank]),
        });
        return _context.Render<TrainingPage>();
    }
}
