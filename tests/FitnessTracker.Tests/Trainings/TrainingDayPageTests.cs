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

public sealed class TrainingDayPageTests : IDisposable
{
    private static readonly DateOnly Today = new(2027, 1, 15);

    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public TrainingDayPageTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<IAppResume>(new FakeAppResume());
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(Today));
        _context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog(
            new Exercise("press", "Bankdrücken"), new Exercise("dips", "Dips"), new Exercise("row", "Rudern")));
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC308_AC309_AC111_exercises_show_hint_and_the_last_two_units_on_request()
    {
        await SeedAsync([.. Enumerable.Range(1, 7).Select(day => Done(day, day % 3 == 0 ? "full" : "push", 20 + day))]);

        var page = Render("push");

        Assert.Empty(page.FindAll("[data-testid=unit], [data-testid=no-unit]"));
        page.Find("#show-units").Change(true);

        var exercises = page.FindAll("[data-testid=exercise]");
        Assert.Equal(["Bankdrücken", "Rudern"], exercises.Select(item => item.QuerySelector("h2")!.TextContent.Trim()));
        Assert.Contains("3 × 10 Wdh.", exercises[0].TextContent);
        var units = exercises[0].QuerySelectorAll("[data-testid=unit]").Select(unit => unit.TextContent).ToArray();
        Assert.Equal(2, units.Length);
        Assert.Contains("07.01.", units[0]);
        Assert.Contains("10 Wdh. × 27 kg", units[0]);
        Assert.Contains("Notiz 7", units[0]);
        Assert.Contains("06.01.", units[1]);
        Assert.Equal("Hinweis 07.01.: Notiz 7", exercises[0].QuerySelector("[data-testid=hint]")!.TextContent.Trim());
        Assert.Equal("Ersatz: Dips: 2 × 8 Wdh.", exercises[0].QuerySelector("[data-testid=substitute]")!.TextContent.Trim());
        Assert.Equal("Noch keine Einheit", exercises[1].QuerySelector("[data-testid=no-unit]")!.TextContent.Trim());

        page.Find("#show-units").Change(false);
        Assert.Empty(page.FindAll("[data-testid=unit], [data-testid=no-unit]"));
    }

    [Fact]
    public async Task AC112_AC113_tap_on_home_opens_the_day_and_start_opens_the_training()
    {
        await SeedAsync();
        var link = _context.Render<Home>().FindAll("[data-testid=day] a")[0];
        Assert.Equal("trainingstage/push", link.GetAttribute("href"));
        Assert.Null(_store.Data.RunningTraining);

        Render("push").Find("#start").Click();

        Assert.Equal(("push", Today), (_store.Data.RunningTraining!.DayId, _store.Data.RunningTraining.Date));
        Assert.Equal(["press", "row"], _store.Data.RunningTraining.Exercises.Select(exercise => exercise.ExerciseId));
        Assert.EndsWith("/training", _context.Services.GetRequiredService<NavigationManager>().Uri);
    }

    [Theory]
    [InlineData("empty", false, "noch ohne Übungen", "im Plan „Winter“")]
    [InlineData("other", false, "nicht zum aktiven Plan", "nicht im aktiven Plan")]
    [InlineData("push", true, "läuft bereits ein Training", "im Plan „Winter“")]
    public async Task AC114_start_is_blocked_with_the_reason(string dayId, bool isRunning, string reason, string planLine)
    {
        await SeedAsync();
        if (isRunning)
        {
            await _store.SaveAsync(_store.Data with { RunningTraining = new("winter", "push", "Push-Day", Today, []) });
        }

        var page = Render(dayId);

        Assert.Empty(page.FindAll("#start"));
        Assert.Contains(reason, page.Find("[data-testid=start-blocked]").TextContent);
        Assert.Contains(planLine, page.Find("[data-testid=plan-line]").TextContent);
    }

    [Fact]
    public void Unknown_day_is_reported()
    {
        Assert.Equal("Diesen Trainingstag gibt es nicht.", Render("missing").Find("[role=alert]").TextContent.Trim());
    }

    private static FinishedTraining Done(int day, string dayId, decimal weight) => new("winter", dayId, new(2027, 1, day))
    {
        Exercises =
        [
            new("press", "Bankdrücken", CountingMode.Repetitions, [new(10, weight)]) { IsDone = true, Note = $"Notiz {day}" },
        ],
    };

    private IRenderedComponent<TrainingDayPage> Render(string id) =>
        _context.Render<TrainingDayPage>(parameters => parameters.Add(page => page.Id, id));

    private Task SeedAsync(params FinishedTraining[] trainings) => _store.SaveAsync(AppData.Empty with
    {
        TrainingPlans = new(
            [new("winter", "Winter", new(2027, 1, 1), new(2027, 3, 1), WeeklyGoals.Default, ["push", "empty"])]),
        TrainingDays = new(
        [
            new("push", "Push-Day")
            {
                Exercises = [new(new("press", 3, 10), new("dips", 2, 8)), new(new("row", 3, 10))],
            },
            new("empty", "Leer"),
            new("other", "Anderer") { Exercises = [new(new("press", 3, 10))] },
        ]),
        FinishedTrainings = trainings,
    });
}
