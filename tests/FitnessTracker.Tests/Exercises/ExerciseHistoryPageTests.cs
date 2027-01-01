using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Trainings;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.Exercises;

public sealed class ExerciseHistoryPageTests : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public ExerciseHistoryPageTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(new DateOnly(2027, 1, 15)));
        _context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog(
            new Exercise("press", "Bankdrücken") { OriginalName = "Press", Description = "Langsam senken." }));
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC125_unit_shows_date_sets_total_and_note()
    {
        await SeedAsync(
            Training(new(2026, 12, 28), new TrainingSet(10, 20), new(10, 22.5m), new(10, 25)) with { Id = "old" },
            Training(new(2027, 1, 4), CountingMode.Seconds, new TrainingSet(45, null)));
        var old = _store.Data.FinishedTrainings[0].Exercises[0] with { Note = "höheres Gewicht" };
        await _store.SaveAsync(_store.Data.ChangeFinishedTraining("old", old));

        var page = Render();

        var units = page.FindAll("[data-testid=unit]").Select(unit => unit.TextContent).ToArray();
        Assert.Equal(2, units.Length);
        Assert.Contains("04.01.", units[0]);
        Assert.DoesNotContain("2027", units[0]);
        Assert.Contains("1 × 45 Sek.", units[0]);
        Assert.Contains("Gesamt –", units[0]);
        Assert.Contains("28.12.2026", units[1]);
        Assert.Contains("10 Wdh. × 20 / 22,5 / 25 kg", units[1]);
        Assert.Contains("Gesamt 675 kg", units[1]);
        Assert.Contains("höheres Gewicht", units[1]);
        Assert.Equal("Hinweis 28.12.2026: höheres Gewicht", page.Find("[data-testid=hint]").TextContent.Trim());
    }

    [Fact]
    public async Task AC125_more_than_five_units_are_shown_on_request()
    {
        await SeedAsync([.. Enumerable.Range(1, 7).Select(day => Training(new(2027, 1, day), new TrainingSet(10, day)))]);
        var page = Render();
        Assert.Equal(5, page.FindAll("[data-testid=unit]").Count);
        Assert.Contains("7 Einheiten", page.Find("#show-all").TextContent);

        page.Find("#show-all").Click();

        Assert.Equal(7, page.FindAll("[data-testid=unit]").Count);
        Assert.Empty(page.FindAll("#show-all"));
    }

    [Fact]
    public void AC111_AC127_without_unit_this_is_said_and_images_come_last()
    {
        var page = Render();

        Assert.Equal("Noch keine Einheit", page.Find("[data-testid=no-unit]").TextContent.Trim());
        Assert.Contains("Langsam senken.", page.Markup);
        Assert.True(page.Markup.IndexOf("<img", StringComparison.Ordinal)
            > page.Markup.IndexOf("Langsam senken.", StringComparison.Ordinal));
        Assert.Empty(page.FindAll("#exercise-name"));
    }

    [Fact]
    public async Task AC126_corrected_and_deleted_trainings_change_history_total_and_hint()
    {
        await SeedAsync(
            Training(new(2027, 1, 4), new TrainingSet(10, 20)) with { Id = "first" },
            Training(new(2027, 1, 6), new TrainingSet(10, 30)) with { Id = "second" });
        var corrected = _store.Data.FinishedTrainings[0].Exercises[0].ChangeWeight(0, 25) with { Note = "gut" };

        await _store.SaveAsync(_store.Data.ChangeFinishedTraining("first", corrected).DeleteFinishedTraining("second"));

        var page = Render();
        Assert.Contains("Gesamt 250 kg", Assert.Single(page.FindAll("[data-testid=unit]")).TextContent);
        Assert.Equal("Hinweis 04.01.: gut", page.Find("[data-testid=hint]").TextContent.Trim());
    }

    private static FinishedTraining Training(DateOnly date, params TrainingSet[] sets) =>
        Training(date, CountingMode.Repetitions, sets);

    private static FinishedTraining Training(DateOnly date, CountingMode mode, params TrainingSet[] sets) =>
        new("winter", "push", date) { Exercises = [new("press", "Bankdrücken", mode, sets) { IsDone = true }] };

    private Task SeedAsync(params FinishedTraining[] trainings) =>
        _store.SaveAsync(AppData.Empty with { FinishedTrainings = trainings });

    private IRenderedComponent<ExerciseDetailsPage> Render() =>
        _context.Render<ExerciseDetailsPage>(parameters => parameters.Add(page => page.Id, "press"));
}
