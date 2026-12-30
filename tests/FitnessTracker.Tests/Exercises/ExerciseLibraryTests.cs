using FitnessTracker.Domain.Exercises;

namespace FitnessTracker.Tests.Exercises;

public class ExerciseLibraryTests
{
    private static readonly Guid PlankId = Guid.NewGuid();
    private static readonly Guid SquatId = Guid.NewGuid();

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
}
