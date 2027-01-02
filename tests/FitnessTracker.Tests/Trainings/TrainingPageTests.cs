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

public sealed class TrainingPageTests : IDisposable
{
    private static readonly DateOnly Today = new(2027, 1, 15);

    private static readonly TrainingPlan Winter = new(
        "winter",
        "Winter",
        new DateOnly(2027, 1, 1),
        new DateOnly(2027, 3, 1),
        WeeklyGoals.Default,
        ["push", "full"]);

    private static readonly TrainingDays Days = new(
        [new("push", "Push-Day") { Exercises = [new(new("press", 3, 10))] }, new("full", "Ganzkörpertag")]);

    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public TrainingPageTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<IAppResume>(new FakeAppResume());
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(Today));
        _context.Services.AddSingleton<IExerciseCatalog>(
            new InMemoryExerciseCatalog(new Exercise("press", "Schulterdrücken")));
    }

    public void Dispose() => _context.Dispose();

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AC017_running_training_can_only_be_continued(bool hasActivePlan)
    {
        await _store.SaveAsync(AppData.Empty with
        {
            TrainingPlans = new(hasActivePlan ? [Winter] : []),
            TrainingDays = Days,
            RunningTraining = Running(new TrainingSet(10, 20)),
        });

        var home = _context.Render<Home>();

        var link = home.FindAll("a").Single(link => link.TextContent.Trim() == "Training fortsetzen");
        Assert.Equal("training", link.GetAttribute("href"));
        Assert.Contains("Push-Day", home.Find("[data-testid=running]").TextContent);
        Assert.Empty(home.FindAll("[data-testid=day] button"));
    }

    [Fact]
    public async Task AC011_training_shows_the_prefilled_values_and_the_note()
    {
        await _store.SaveAsync(AppData.Empty with
        {
            RunningTraining = Running(new(10, 20), new(10, 22.5m), new(10, 25)),
        });

        var page = _context.Render<TrainingPage>();

        Assert.Equal("Push-Day", page.Find("h1").TextContent.Trim());
        var row = Assert.Single(page.FindAll("[data-testid=exercise]")).TextContent;
        Assert.Contains("Schulterdrücken", row);
        Assert.Equal(["20", "22,5", "25"], Enumerable.Range(1, 3).Select(set => page.Find($"#exercise-1-weight-{set}").GetAttribute("value")));
        Assert.Equal(["10", "10", "10"], Enumerable.Range(1, 3).Select(set => page.Find($"#exercise-1-amount-{set}").GetAttribute("value")));
        Assert.Contains("langsam", row);
    }

    [Theory]
    [InlineData("10 10 7", "20 22.5 25", "10 / 10 / 7 Wdh. × 20 / 22,5 / 25 kg")]
    [InlineData("10 10 10", "- - -", "3 × 10 Wdh.")]
    [InlineData("10 8", "- -", "10 / 8 Wdh.")]
    [InlineData("10 10", "- 20", "10 Wdh. × – / 20 kg")]
    public void AC011_text_shows_one_value_for_equal_sets_and_omits_missing_weights(
        string amounts, string weights, string expected)
    {
        var sets = amounts.Split(' ').Zip(weights.Split(' '), (amount, weight) => new TrainingSet(
            int.Parse(amount),
            weight == "-" ? null : decimal.Parse(weight, System.Globalization.CultureInfo.InvariantCulture)));

        Assert.Equal(expected, Running([.. sets]).Exercises[0].SetsText());
    }

    [Fact]
    public void Training_page_without_running_training_links_to_the_start_page()
    {
        var page = _context.Render<TrainingPage>();

        Assert.Contains("Es läuft kein Training.", page.Markup);
        Assert.Equal("", page.Find("a").GetAttribute("href"));
    }

    private static RunningTraining Running(params TrainingSet[] sets) => new(
        "winter",
        "push",
        "Push-Day",
        Today,
        [new("press", "Schulterdrücken", CountingMode.Repetitions, sets) { Note = "langsam" }]);
}
