using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Domain.Trainings;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.Exercises;

public sealed class ImageTests
{
    private const string Base =
        "https://raw.githubusercontent.com/yuhonas/free-exercise-db/a304abf2afcf2d2e89db658431f2a1ae52b5ebf1/exercises/";

    private static readonly Exercise[] Catalog =
    [
        new("press", "Press") { OriginalName = "Press" },
        new("dips", "Dips") { OriginalName = "Dips" },
        new("squat", "Squat") { OriginalName = "Squat" },
    ];

    private readonly InMemoryAppDataStore _inner = new();
    private readonly RecordingCache _cache = new();

    [Fact]
    public async Task AC047_saving_a_plan_keeps_the_images_of_main_and_substitute_exercises()
    {
        var store = Store();

        await store.SaveAsync(DataWithPlan());

        Assert.Equal([$"{Base}press/0.jpg", $"{Base}press/1.jpg", $"{Base}dips/0.jpg", $"{Base}dips/1.jpg"], _cache.Urls);
        Assert.Single(_inner.Data.TrainingPlans.Plans);
    }

    [Fact]
    public async Task AC047_unchanged_plans_do_not_request_the_images_again()
    {
        var store = Store();
        await store.SaveAsync(DataWithPlan());

        await store.SaveAsync(DataWithPlan());

        Assert.Equal(4, _cache.Urls.Count);
    }

    [Fact]
    public async Task AC047_a_failing_cache_does_not_break_saving()
    {
        _cache.Fails = true;

        await Store().SaveAsync(DataWithPlan());

        Assert.NotEmpty(_inner.Data.TrainingPlans.Plans);
    }

    [Fact]
    public async Task AC014_the_opened_exercise_shows_its_catalog_images()
    {
        using var context = new BunitContext();
        context.Services.AddSingleton<IAppDataStore>(_inner);
        context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(new DateOnly(2027, 1, 15)));
        context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog(Catalog));
        await _inner.SaveAsync(AppData.Empty with
        {
            RunningTraining = new("winter", "push", "Push-Day", new(2027, 1, 15),
                [new("press", "Press", CountingMode.Repetitions, [new(10, null)])]),
        });
        var page = context.Render<TrainingPage>();
        Assert.Empty(page.FindAll("img"));

        page.Find("#exercise-1-open").Click();

        Assert.Equal([$"{Base}press/0.jpg", $"{Base}press/1.jpg"], page.FindAll("img").Select(image => image.GetAttribute("src")));
    }

    [Fact]
    public void AC047_own_exercises_have_no_images()
    {
        Assert.Empty(CatalogImages.UrlsFor(new Exercise("own", "Eigene")));
    }

    private ImageKeepingDataStore Store() => new(_inner, new InMemoryExerciseCatalog(Catalog), _cache);

    private static AppData DataWithPlan() => AppData.Empty with
    {
        TrainingPlans = new(
        [
            new("winter", "Winter", new(2027, 1, 1), new(2027, 3, 1), WeeklyGoals.Default,
                [new("push", "Push-Day") { Exercises = [new(new("press", 3, 10), new("dips", 3, 10))] }]),
        ]),
    };

    private sealed class RecordingCache : IImageCache
    {
        public List<string> Urls { get; } = [];

        public bool Fails { get; set; }

        public Task KeepAsync(IReadOnlyList<string> urls)
        {
            Urls.AddRange(urls);
            return Fails ? Task.FromException(new IOException("No space.")) : Task.CompletedTask;
        }
    }
}
