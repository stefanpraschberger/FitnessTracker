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

public sealed class SubstituteAndUnplannedTests : IDisposable
{
    private static readonly DateOnly Today = new(2027, 1, 15);

    private static readonly Exercise[] Catalog =
    [
        new("press", "Schulterdrücken"),
        new("dips", "Dips"),
        new("plank", "Plank") { CountingMode = CountingMode.Seconds },
        new("squat", "Kniebeuge"),
    ];

    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public SubstituteAndUnplannedTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(Today));
        _context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog(Catalog));
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC015_switching_shows_the_substitute_with_its_own_prefill()
    {
        var page = await StartAsync();

        page.Find("#exercise-1-open").Click();
        page.Find("#exercise-1-switch").Click();

        var exercise = Assert.Single(_store.Data.RunningTraining!.Exercises);
        Assert.Equal("dips", exercise.ExerciseId);
        Assert.Equal([new(8, 5), new(8, 5)], exercise.Sets);
        Assert.Equal("Dips", page.Find("[data-testid=exercise] h2").TextContent.Trim());
        Assert.Equal(("5", "8"), (page.Find("#exercise-1-weight-2").GetAttribute("value"), page.Find("#exercise-1-amount-2").GetAttribute("value")));

        page.Find("#exercise-1-switch").Click();
        Assert.Equal("press", _store.Data.RunningTraining!.Exercises[0].ExerciseId);
    }

    [Fact]
    public async Task AC015_the_next_training_uses_the_main_exercise_again()
    {
        var page = await StartAsync();
        page.Find("#exercise-1-open").Click();
        page.Find("#exercise-1-switch").Click();
        page.Find("#exercise-1-done").Click();
        page.Find("#finish").Click();

        var next = _store.Data.StartTraining("push", Library(), Today).RunningTraining!;

        Assert.Equal("press", Assert.Single(next.Exercises).ExerciseId);
    }

    [Fact]
    public async Task AC041_done_exercise_cannot_be_switched()
    {
        var page = await StartAsync();
        page.Find("#exercise-1-done").Click();
        page.Find("#exercise-1-open").Click();

        Assert.True(page.Find("#exercise-1-switch").HasAttribute("disabled"));
    }

    [Fact]
    public async Task AC042_added_exercise_without_history_gets_defaults_and_the_plan_stays()
    {
        var page = await StartAsync();
        var days = _store.Data.TrainingDays;

        Add(page, "Plank");

        var added = _store.Data.RunningTraining!.Exercises[1];
        Assert.Equal([new(30, null), new(30, null), new(30, null)], added.Sets);
        Assert.Same(days, _store.Data.TrainingDays);
    }

    [Fact]
    public async Task AC042_added_exercise_takes_sets_amounts_and_weights_from_the_last_time()
    {
        var page = await StartAsync();

        Add(page, "Kniebeuge");

        Assert.Equal([new(6, 80), new(5, 85)], _store.Data.RunningTraining!.Exercises[1].Sets);
    }

    [Theory]
    [InlineData("Schulterdrücken")]
    [InlineData("Dips")]
    public async Task AC043_exercise_that_is_already_in_the_training_is_rejected(string name)
    {
        var page = await StartAsync();

        Add(page, name);

        Assert.Single(_store.Data.RunningTraining!.Exercises);
        Assert.Contains("schon", page.Find("[role=alert]").TextContent);
    }

    private static void Add(IRenderedComponent<TrainingPage> page, string name)
    {
        page.Find("#add-exercise").Click();
        page.Find("#add-search").Input(name);
        page.FindAll("[data-testid=pick]").Single(pick => pick.TextContent.Trim() == name).Click();
    }

    private static ExerciseLibrary Library() => new(Catalog, SavedExercises.Empty);

    private async Task<IRenderedComponent<TrainingPage>> StartAsync()
    {
        var data = AppData.Empty with
        {
            TrainingPlans = new(
            [
                new("winter", "Winter", new(2027, 1, 1), new(2027, 3, 1), WeeklyGoals.Default,
                    ["push"]),
            ]),
            TrainingDays = new([new("push", "Push-Day") { Exercises = [new(new("press", 3, 10), new("dips", 2, 8))] }]),
            FinishedTrainings =
            [
                new("winter", "push", Today.AddDays(-7))
                {
                    Exercises =
                    [
                        new("dips", "Dips", CountingMode.Repetitions, [new(12, 5)]) { IsDone = true },
                        new("squat", "Kniebeuge", CountingMode.Repetitions, [new(6, 80), new(5, 85)]) { IsDone = true },
                    ],
                },
            ],
        };
        await _store.SaveAsync(data.StartTraining("push", Library(), Today));
        return _context.Render<TrainingPage>();
    }
}
