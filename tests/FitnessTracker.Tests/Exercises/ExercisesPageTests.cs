using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.Exercises;

public sealed class ExercisesPageTests : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public ExercisesPageTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog());
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public void AC009_added_exercise_is_saved_and_listed()
    {
        var page = _context.Render<ExercisesPage>();

        AddExercise(page, "Plank");

        Assert.Equal("Plank", Assert.Single(page.FindAll("[data-testid=exercise]")).TextContent.Trim());
        Assert.Equal("Plank", Assert.Single(_store.Data.OwnExercises.Exercises).Name);
    }

    [Fact]
    public void AC009_search_narrows_the_list()
    {
        var page = _context.Render<ExercisesPage>();
        AddExercise(page, "Plank");
        AddExercise(page, "Kniebeuge");

        page.Find("input[type=search]").Input("knie");

        Assert.Equal("Kniebeuge", Assert.Single(page.FindAll("[data-testid=exercise]")).TextContent.Trim());
    }

    [Theory]
    [InlineData("plank", "Es gibt schon eine Übung mit diesem Namen.")]
    [InlineData(" ", "Bitte gib einen Namen ein.")]
    public void AC038_rejected_name_shows_the_reason_and_saves_nothing(string name, string reason)
    {
        var page = _context.Render<ExercisesPage>();
        AddExercise(page, "Plank");

        AddExercise(page, name);

        Assert.Equal(reason, page.Find("[role=alert]").TextContent.Trim());
        Assert.Single(_store.Data.OwnExercises.Exercises);
    }

    [Fact]
    public void AC007_catalog_exercises_are_listed_and_link_to_their_details()
    {
        _context.Services.AddSingleton<IExerciseCatalog>(
            new InMemoryExerciseCatalog(new Exercise("Squat", "Squat") { OriginalName = "Squat" }));

        var page = _context.Render<ExercisesPage>();

        var exercise = Assert.Single(page.FindAll("[data-testid=exercise]"));
        Assert.Equal("Squat", exercise.TextContent.Trim());
        Assert.Equal("uebungen/Squat", exercise.QuerySelector("a")!.GetAttribute("href"));
    }

    private static void AddExercise(IRenderedComponent<ExercisesPage> page, string name)
    {
        page.Find("#exercise-name").Input(name);
        page.Find("form").Submit();
    }
}
