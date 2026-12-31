using FitnessTracker.Domain.Exercises;

namespace FitnessTracker.Tests.Exercises;

public class ExerciseLibraryTests
{
    private static readonly string PlankId = "plank";
    private static readonly string SquatId = "squat";

    [Fact]
    public void AC009_exercise_added_by_name_only_counts_repetitions()
    {
        var library = ExerciseLibrary.Empty.Add(PlankId, "  Plank ");

        var exercise = Assert.Single(library.Exercises);
        Assert.Equal(new Exercise(PlankId, "Plank"), exercise);
        Assert.Equal(CountingMode.Repetitions, exercise.CountingMode);
    }

    [Theory]
    [InlineData("Plank")]
    [InlineData("plan")]
    [InlineData("LANK")]
    public void AC009_search_finds_an_added_exercise(string text)
    {
        var library = ExerciseLibrary.Empty.Add(PlankId, "Plank").Add(SquatId, "Kniebeuge");

        var exercise = Assert.Single(library.Search(text));

        Assert.Equal(PlankId, exercise.Id);
    }

    [Theory]
    [InlineData("Plank")]
    [InlineData("plank")]
    [InlineData(" PLANK ")]
    public void AC038_name_already_in_use_is_a_duplicate(string name)
    {
        var library = ExerciseLibrary.Empty.Add(PlankId, "Plank");

        Assert.Equal(NameProblem.Duplicate, library.CheckName(name));
        Assert.Throws<ArgumentException>(() => library.Add(SquatId, name));
    }

    [Fact]
    public void AC038_renaming_to_another_exercises_name_is_rejected()
    {
        var library = ExerciseLibrary.Empty.Add(PlankId, "Plank").Add(SquatId, "Kniebeuge");

        Assert.Equal(NameProblem.Duplicate, library.CheckName("plank", SquatId));
        Assert.Throws<ArgumentException>(() => library.Rename(SquatId, "plank"));
    }

    [Fact]
    public void AC038_exercise_may_change_the_spelling_of_its_own_name()
    {
        var library = ExerciseLibrary.Empty.Add(PlankId, "plank").Rename(PlankId, "Plank");

        Assert.Equal("Plank", Assert.Single(library.Exercises).Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AC039_empty_name_is_rejected(string name)
    {
        Assert.Equal(NameProblem.Empty, ExerciseLibrary.Empty.CheckName(name));
        Assert.Throws<ArgumentException>(() => ExerciseLibrary.Empty.Add(PlankId, name));
    }

    [Theory]
    [InlineData("press")]
    [InlineData("SCHULTER")]
    public void AC007_search_finds_a_catalog_exercise_by_original_and_own_name(string text)
    {
        var library = WithCatalog().Rename("Shoulder_Press", "Schulterdrücken");

        var exercise = Assert.Single(library.Search(text));

        Assert.Equal("Schulterdrücken", exercise.Name);
    }

    [Fact]
    public void AC007_empty_search_lists_catalog_and_own_exercises_by_name()
    {
        var library = WithCatalog().Add("own", "Kniebeuge");

        Assert.Equal(["Kniebeuge", "Shoulder Press", "Squat"], library.Search("").Select(exercise => exercise.Name));
    }

    [Fact]
    public void AC008_own_name_and_description_replace_the_catalog_text()
    {
        var library = WithCatalog()
            .Rename("Shoulder_Press", "Schulterdrücken")
            .Describe("Shoulder_Press", "Ellbogen vor dem Körper.");

        var exercise = library.Exercises.Single(exercise => exercise.Id == "Shoulder_Press");

        Assert.Equal("Schulterdrücken", exercise.Name);
        Assert.Equal("Shoulder Press", exercise.OriginalName);
        Assert.Equal("Ellbogen vor dem Körper.", exercise.Description);
    }

    [Fact]
    public void AC008_only_changed_catalog_exercises_are_saved()
    {
        var saved = WithCatalog().Rename("Shoulder_Press", "Schulterdrücken").Saved;

        Assert.Equal("Shoulder_Press", Assert.Single(saved.Exercises).Id);
    }

    [Fact]
    public void AC037_exercise_can_be_switched_to_seconds_and_back()
    {
        var inSeconds = WithCatalog().CountIn("Squat", CountingMode.Seconds);
        var inRepetitions = inSeconds.CountIn("Squat", CountingMode.Repetitions);

        Assert.Equal(CountingMode.Seconds, inSeconds.Exercises.Single(exercise => exercise.Id == "Squat").CountingMode);
        Assert.Equal(CountingMode.Repetitions, inRepetitions.Exercises.Single(exercise => exercise.Id == "Squat").CountingMode);
    }

    [Fact]
    public void AC038_name_of_a_catalog_exercise_is_already_in_use()
    {
        Assert.Equal(NameProblem.Duplicate, WithCatalog().CheckName("squat"));
    }

    private static ExerciseLibrary WithCatalog() => new(
        [
            new Exercise("Squat", "Squat") { OriginalName = "Squat" },
            new Exercise("Shoulder_Press", "Shoulder Press") { OriginalName = "Shoulder Press", Description = "Press up." },
        ],
        SavedExercises.Empty);
}
