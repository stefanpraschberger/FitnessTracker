using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Activities;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Domain.Trainings;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.History;

public sealed class PastTrainingTests : IDisposable
{
    private static readonly DateOnly Today = new(2027, 1, 15);

    private static readonly TrainingPlan Winter = new(
        "winter", "Winter", new(2027, 1, 1), new(2027, 3, 1), WeeklyGoals.Default,
        ["push", "pull"]);

    private static readonly TrainingDays Days = new(
    [
        new("push", "Push-Day") { Exercises = [new(new("press", 2, 10))] },
        new("pull", "Pull-Day") { Exercises = [new(new("press", 2, 10))] },
    ]);

    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public PastTrainingTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(Today));
        _context.Services.AddSingleton<IExerciseCatalog>(
            new InMemoryExerciseCatalog(new Exercise("press", "Schulterdrücken")));
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC048_trainings_are_listed_newest_first_and_can_be_opened()
    {
        await SeedAsync(Finished("old", "push", 4, 20), Finished("new", "pull", 12, 30), Finished("mid", "push", 8, 25));

        var page = _context.Render<TrainingsPage>();

        Assert.Equal(
            ["12.01.2027 – Pull-Day", "08.01.2027 – Push-Day", "04.01.2027 – Push-Day"],
            page.FindAll("[data-testid=training] a").Select(link => link.TextContent.Trim()));
        Assert.Equal("trainings/new", page.Find("[data-testid=training] a").GetAttribute("href"));
    }

    [Fact]
    public async Task AC019_values_of_a_past_training_can_be_corrected_and_feed_the_prefill()
    {
        await SeedAsync(Finished("old", "push", 4, 20));
        var page = _context.Render<TrainingDetailsPage>(parameters => parameters.Add(p => p.Id, "old"));

        page.Find("#exercise-1-weight-1").Change("42,5");

        var training = Assert.Single(_store.Data.FinishedTrainings);
        Assert.Equal((new DateOnly(2027, 1, 4), "push"), (training.Date, training.DayId));
        Assert.Equal(42.5m, training.Exercises[0].Sets[0].Weight);
        Assert.Empty(page.FindAll("input[type=date]"));
        var library = new ExerciseLibrary([new Exercise("press", "Schulterdrücken")], SavedExercises.Empty);
        var next = _store.Data.StartTraining("push", library, Today).RunningTraining!;
        Assert.Equal(42.5m, next.Exercises[0].Sets[0].Weight);
    }

    [Fact]
    public async Task AC049_deleting_after_confirmation_removes_it_from_week_highlight_and_prefill()
    {
        await SeedAsync(Finished("old", "push", 11, 20), Finished("new", "pull", 12, 30));
        var page = _context.Render<TrainingDetailsPage>(parameters => parameters.Add(p => p.Id, "new"));

        page.Find("#delete-training").Click();
        Assert.Equal(2, _store.Data.FinishedTrainings.Count);
        page.Find("#delete-training-confirm").Click();

        Assert.Equal("old", Assert.Single(_store.Data.FinishedTrainings).Id);
        var gym = new WeekSummary(_store.Data, Today).EntriesOf(Week.Of(Today))[0];
        Assert.Equal(("Gym", 1, (int?)3), (gym.Kind.Name, gym.Count, gym.Goal));
        Assert.Equal("pull", Winter.NextDayId(_store.Data.FinishedTrainings));
        Assert.Equal(20, new TrainingHistory(_store.Data.FinishedTrainings).LastDone("press")!.Sets[0].Weight);
    }

    [Fact]
    public async Task AC050_backfilled_training_keeps_its_date_and_uses_weights_from_before()
    {
        await SeedAsync(Finished("old", "push", 4, 20), Finished("new", "push", 12, 30));
        var page = _context.Render<BackfillPage>();

        page.Find("#backfill-date").Change("2027-01-08");
        page.FindAll("[data-testid=backfill-day]").Single(day => day.TextContent.Trim() == "Pull-Day").Click();

        var running = _store.Data.RunningTraining!;
        Assert.Equal((new DateOnly(2027, 1, 8), "pull"), (running.Date, running.DayId));
        Assert.Equal(20, running.Exercises[0].Sets[0].Weight);
        var done = _store.Data with { RunningTraining = running.Change(running.Exercises[0] with { IsDone = true }) };
        Assert.Equal(new DateOnly(2027, 1, 8), done.FinishTraining().FinishedTrainings[^1].Date);
    }

    [Theory]
    [InlineData("2026-12-20", "kein Plan")]
    [InlineData("2027-01-15", "vor heute")]
    public async Task AC054_date_without_plan_or_not_in_the_past_is_rejected_with_the_reason(string date, string reason)
    {
        await SeedAsync();
        var page = _context.Render<BackfillPage>();

        page.Find("#backfill-date").Change(date);

        Assert.Contains(reason, page.Find("[role=alert]").TextContent);
        Assert.Empty(page.FindAll("[data-testid=backfill-day]"));
    }

    [Fact]
    public async Task AC017_no_backfill_while_a_training_is_running()
    {
        await _store.SaveAsync(AppData.Empty with
        {
            TrainingPlans = new([Winter]),
            TrainingDays = Days,
            RunningTraining = new("winter", "push", "Push-Day", Today, []),
        });

        var page = _context.Render<BackfillPage>();

        Assert.Empty(page.FindAll("#backfill-date"));
        Assert.Contains("läuft bereits", page.Markup);
    }

    private static FinishedTraining Finished(string id, string dayId, int day, decimal weight) =>
        new("winter", dayId, new(2027, 1, day))
        {
            Id = id,
            DayName = dayId == "push" ? "Push-Day" : "Pull-Day",
            Exercises = [new("press", "Schulterdrücken", CountingMode.Repetitions, [new(10, weight)]) { IsDone = true }],
        };

    private Task SeedAsync(params FinishedTraining[] trainings) =>
        _store.SaveAsync(AppData.Empty with { TrainingPlans = new([Winter]), TrainingDays = Days, FinishedTrainings = trainings });
}
