using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.Exercises;

public sealed class ExerciseDetailsPageTests : IDisposable
{
    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();

    public ExerciseDetailsPageTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(new DateOnly(2027, 1, 15)));
        _context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog(
            new Exercise("Plank", "Plank") { OriginalName = "Plank", Description = "Hold the position." },
            new Exercise("Squat", "Squat") { OriginalName = "Squat" }));
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public void AC008_AC037_changed_name_text_and_counting_mode_are_saved()
    {
        var page = RenderPlank();
        Assert.Equal("Hold the position.", page.Find("#exercise-description").GetAttribute("value"));

        page.Find("#exercise-name").Input("Unterarmstütz");
        page.Find("#exercise-description").Input("Körper gerade halten.");
        page.Find("#exercise-counting-mode").Change("Seconds");
        page.Find("form").Submit();

        var saved = Assert.Single(_store.Data.OwnExercises.Exercises);
        Assert.Equal(
            new Exercise("Plank", "Unterarmstütz")
            {
                OriginalName = "Plank",
                Description = "Körper gerade halten.",
                CountingMode = CountingMode.Seconds,
            },
            saved);
        Assert.Equal("Gespeichert.", page.Find("[role=status]").TextContent.Trim());
    }

    [Theory]
    [InlineData("squat", "Es gibt schon eine Übung mit diesem Namen.")]
    [InlineData(" ", "Bitte gib einen Namen ein.")]
    public void AC038_rejected_name_shows_the_reason_and_saves_nothing(string name, string reason)
    {
        var page = RenderPlank();

        page.Find("#exercise-name").Input(name);
        page.Find("form").Submit();

        Assert.Equal(reason, page.Find("[role=alert]").TextContent.Trim());
        Assert.Empty(_store.Data.OwnExercises.Exercises);
    }

    [Fact]
    public void Unknown_exercise_is_reported()
    {
        var page = _context.Render<ExerciseDetailsPage>(parameters => parameters.Add(page => page.Id, "missing"));

        Assert.Equal("Diese Übung gibt es nicht.", page.Find("[role=alert]").TextContent.Trim());
    }

    private IRenderedComponent<ExerciseDetailsPage> RenderPlank()
    {
        var page = _context.Render<ExerciseDetailsPage>(parameters => parameters.Add(page => page.Id, "Plank"));
        page.Find("#edit-exercise").Click();
        return page;
    }
}
