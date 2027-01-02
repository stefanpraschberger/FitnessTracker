using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Domain.Trainings;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.Trainings;

public sealed class TrainingNoteTests : IDisposable
{
    private static readonly DateOnly Today = new(2027, 1, 15);

    private static readonly Exercise[] Catalog =
    [
        new("press", "Bankdrücken") { OriginalName = "Press", Description = "Langsam senken." },
        new("dips", "Dips"),
        new("row", "Rudern"),
    ];

    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public TrainingNoteTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(Today));
        _context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog(Catalog));
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC120_AC121_note_is_stored_and_appears_as_hint_next_time_with_an_empty_field()
    {
        var page = await StartAsync(Today);
        page.Find("#exercise-1-open").Click();
        page.Find("#exercise-1-note").Change("höheres Gewicht");
        page.Find("#exercise-1-done").Click();
        page.Find("#finish").Click();
        Assert.Equal("höheres Gewicht", _store.Data.FinishedTrainings[^1].Exercises[0].Note);

        var next = await StartAsync(Today);

        Assert.Equal("Hinweis 15.01.: höheres Gewicht", next.Find("[data-testid=hint]").TextContent.Trim());
        next.Find("#exercise-1-open").Click();
        Assert.True(string.IsNullOrEmpty(next.Find("#exercise-1-note").GetAttribute("value")));
    }

    [Theory]
    [InlineData("press")]
    [InlineData("dips")]
    public async Task AC120_note_stays_with_its_exercise_after_switching(string noted)
    {
        var page = await StartAsync(Today);
        page.Find("#exercise-1-open").Click();
        if (noted == "dips")
        {
            page.Find("#exercise-1-switch").Click();
        }

        page.Find("#exercise-1-note").Change("Schulter zwickt");
        page.Find("#exercise-1-switch").Click();
        page.Find("#exercise-1-done").Click();
        page.Find("#finish").Click();

        var history = new TrainingHistory(_store.Data.FinishedTrainings);
        Assert.Equal(new ExerciseHint(Today, "Schulter zwickt"), history.Hint(noted));
        Assert.Empty(history.Units(noted));
        Assert.Null(history.Hint(noted == "dips" ? "press" : "dips"));
        Assert.Single(history.Units(noted == "dips" ? "press" : "dips"));
    }

    [Fact]
    public async Task AC133_finishing_with_notes_only_warns_first()
    {
        var page = await StartAsync(Today);
        page.Find("#exercise-1-open").Click();
        page.Find("#exercise-1-note").Change("Schulter zwickt");

        page.Find("#finish").Click();
        Assert.Contains("Anmerkungen", page.Find("[data-testid=confirm]").TextContent);
        page.Find("#finish-cancel").Click();
        Assert.NotNull(_store.Data.RunningTraining);

        page.Find("#finish").Click();
        page.Find("#finish-confirm").Click();
        Assert.Null(_store.Data.RunningTraining);
        Assert.Empty(_store.Data.FinishedTrainings);
    }

    [Fact]
    public async Task AC134_new_note_replaces_the_hint_in_the_closed_row()
    {
        var page = await StartAsync(Today, Done("press", 4, 20, "alt"));
        page.Find("#exercise-1-open").Click();
        page.Find("#exercise-1-note").Change("neu");
        page.Find("#exercise-1-open").Click();

        Assert.Empty(page.FindAll("[data-testid=hint]"));
        Assert.Equal("neu", page.Find("[data-testid=note]").TextContent.Trim());
    }

    [Fact]
    public async Task AC313_AC127_last_two_units_are_collapsed_and_images_come_last()
    {
        var page = await StartAsync(
            Today, [.. Enumerable.Range(1, 6).Select(day => Done("press", day, day, null))]);
        Assert.False(page.Find("#exercise-1-units").HasAttribute("open"));
        Assert.Equal(2, page.FindAll("#exercise-1-units [data-testid=unit]").Count);
        Assert.Contains("06.01.", page.Find("[data-testid=unit]").TextContent);

        page.Find("#exercise-1-open").Click();

        string[] order = ["id=\"exercise-1-amount-1\"", "data-testid=\"unit\"", "id=\"exercise-1-note\"", "id=\"exercise-1-switch\"", "Langsam senken.", "<img"];
        var positions = order.Select(text => page.Markup.IndexOf(text, StringComparison.Ordinal)).ToArray();
        Assert.DoesNotContain(-1, positions);
        Assert.Equal(positions.Order(), positions);
    }

    [Fact]
    public async Task AC314_hint_can_be_cleared_for_good()
    {
        var page = await StartAsync(Today, Done("press", 4, 20, "alt"));

        page.Find("#exercise-1-clear-hint").Click();

        Assert.Empty(page.FindAll("[data-testid=hint]"));
        Assert.Empty(_context.Render<TrainingPage>().FindAll("[data-testid=hint]"));
        Assert.Equal("alt", _store.Data.FinishedTrainings[0].Exercises[0].Note);
    }

    [Fact]
    public async Task AC315_clearing_the_own_note_brings_the_hint_back()
    {
        var page = await StartAsync(Today, Done("press", 4, 20, "alt"));
        page.Find("#exercise-1-open").Click();
        page.Find("#exercise-1-note").Change("neu");
        page.Find("#exercise-1-open").Click();

        page.Find("#exercise-1-clear-note").Click();

        Assert.Null(_store.Data.RunningTraining!.Exercises[0].Note);
        Assert.Equal("Hinweis 04.01.: alt", page.Find("[data-testid=hint]").TextContent.Trim());
    }

    [Fact]
    public async Task AC123_substitute_and_added_exercise_show_their_own_hint_and_units()
    {
        var page = await StartAsync(Today, Done("press", 4, 20, "P"), Done("dips", 5, 5, "D"), Done("row", 6, 40, "R"));
        page.Find("#exercise-1-open").Click();

        page.Find("#exercise-1-switch").Click();
        Assert.Equal("Hinweis 05.01.: D", page.Find("[data-testid=hint]").TextContent.Trim());
        Assert.Contains("05.01.", Assert.Single(page.FindAll("[data-testid=unit]")).TextContent);

        page.Find("#add-exercise").Click();
        page.Find("#add-search").Input("Rudern");
        page.Find("[data-testid=pick]").Click();
        Assert.Equal("Hinweis 06.01.: R", page.FindAll("[data-testid=hint]")[1].TextContent.Trim());
    }

    [Fact]
    public async Task AC124_backfilled_training_uses_only_trainings_before_its_date()
    {
        var page = await StartAsync(new(2027, 1, 8), Done("press", 4, 20, "davor"), Done("press", 12, 30, "danach"));

        Assert.Equal("Hinweis 04.01.: davor", page.Find("[data-testid=hint]").TextContent.Trim());
        page.Find("#exercise-1-open").Click();
        Assert.Contains("04.01.", Assert.Single(page.FindAll("[data-testid=unit]")).TextContent);
    }

    [Fact]
    public async Task AC126_correction_changes_the_display_but_not_the_values_of_the_running_training()
    {
        await StartAsync(Today, Done("press", 4, 20, "alt"));
        var old = _store.Data.FinishedTrainings[0];
        await _store.SaveAsync(_store.Data.ChangeFinishedTraining(
            old.Id, old.Exercises[0].ChangeWeight(0, 50) with { Note = "korrigiert" }));

        var page = _context.Render<TrainingPage>();
        page.Find("#exercise-1-open").Click();

        Assert.Equal("Hinweis 04.01.: korrigiert", page.Find("[data-testid=hint]").TextContent.Trim());
        Assert.Contains("50 kg", page.Find("[data-testid=unit]").TextContent);
        Assert.Equal("20", page.Find("#exercise-1-weight-1").GetAttribute("value"));
    }

    private static FinishedTraining Done(string exerciseId, int day, decimal weight, string? note) =>
        new("winter", "push", new(2027, 1, day))
        {
            Exercises = [new(exerciseId, exerciseId, CountingMode.Repetitions, [new(10, weight)]) { IsDone = true, Note = note }],
        };

    private async Task<IRenderedComponent<TrainingPage>> StartAsync(DateOnly date, params FinishedTraining[] trainings)
    {
        var library = new ExerciseLibrary(Catalog, SavedExercises.Empty);
        var data = AppData.Empty with
        {
            TrainingPlans = new(
                [new("winter", "Winter", new(2027, 1, 1), new(2027, 3, 1), WeeklyGoals.Default, ["push"])]),
            TrainingDays = new([new("push", "Push-Day") { Exercises = [new(new("press", 3, 10), new("dips", 2, 8))] }]),
            FinishedTrainings = [.. _store.Data.FinishedTrainings, .. trainings],
        };
        await _store.SaveAsync(date == Today
            ? data.StartTraining("push", library, Today)
            : data.StartPastTraining(date, "push", library, Today));
        return _context.Render<TrainingPage>();
    }
}
