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

public sealed class TrainingPageTests : IDisposable
{
    private static readonly DateOnly Today = new(2027, 1, 15);

    private static readonly TrainingPlan Winter = new(
        "winter",
        "Winter",
        new DateOnly(2027, 1, 1),
        new DateOnly(2027, 3, 1),
        WeeklyGoals.Default,
        [
            new("push", "Push-Day") { Exercises = [new(new("press", 3, 10, "langsam"))] },
            new("full", "Ganzkörpertag"),
        ]);

    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public TrainingPageTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(Today));
        _context.Services.AddSingleton<IExerciseCatalog>(
            new InMemoryExerciseCatalog(new Exercise("press", "Schulterdrücken")));
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC029_one_tap_on_a_training_day_starts_and_opens_the_training()
    {
        await _store.SaveAsync(AppData.Empty with { TrainingPlans = new([Winter]) });
        var home = _context.Render<Home>();

        Assert.Single(home.FindAll("[data-testid=day] button")).Click();

        Assert.Equal("push", _store.Data.RunningTraining?.DayId);
        Assert.Equal(Today, _store.Data.RunningTraining?.Date);
        Assert.EndsWith("/training", _context.Services.GetRequiredService<NavigationManager>().Uri);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AC017_running_training_can_only_be_continued(bool hasActivePlan)
    {
        await _store.SaveAsync(AppData.Empty with
        {
            TrainingPlans = new(hasActivePlan ? [Winter] : []),
            RunningTraining = Running(new TrainingSet(10, 20)),
        });

        var home = _context.Render<Home>();

        var link = home.FindAll("a").Single(link => link.TextContent.Trim() == "Training fortsetzen");
        Assert.Equal("training", link.GetAttribute("href"));
        Assert.Contains("Push-Day", home.Find("[data-testid=running]").TextContent);
        Assert.Empty(home.FindAll("[data-testid=day] button"));
    }

    [Fact]
    public async Task AC011_training_shows_the_prefilled_values_and_the_comment()
    {
        await _store.SaveAsync(AppData.Empty with
        {
            RunningTraining = Running(new(10, 20), new(10, 22.5m), new(10, 25)),
        });

        var page = _context.Render<TrainingPage>();

        Assert.Equal("Push-Day", page.Find("h1").TextContent.Trim());
        var row = Assert.Single(page.FindAll("[data-testid=exercise]")).TextContent;
        Assert.Contains("Schulterdrücken: 10 Wdh. × 20 / 22,5 / 25 kg", row);
        Assert.Contains("langsam", row);
    }

    [Theory]
    [InlineData("10 10 7", "20 22.5 25", "10 / 10 / 7 Wdh. × 20 / 22,5 / 25 kg")]
    [InlineData("10 10 10", "- - -", "3 × 10 Wdh.")]
    [InlineData("10 8", "- -", "10 / 8 Wdh.")]
    [InlineData("10 10", "- 20", "10 Wdh. × – / 20 kg")]
    public async Task AC011_row_shows_one_value_for_equal_sets_and_omits_missing_weights(
        string amounts, string weights, string expected)
    {
        var sets = amounts.Split(' ').Zip(weights.Split(' '), (amount, weight) => new TrainingSet(
            int.Parse(amount),
            weight == "-" ? null : decimal.Parse(weight, System.Globalization.CultureInfo.InvariantCulture)));
        await _store.SaveAsync(AppData.Empty with { RunningTraining = Running([.. sets]) });

        var page = _context.Render<TrainingPage>();

        Assert.Contains($"Schulterdrücken: {expected}", page.Find("[data-testid=exercise]").TextContent);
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
        [new("press", "Schulterdrücken", CountingMode.Repetitions, sets) { Comment = "langsam" }]);
}
