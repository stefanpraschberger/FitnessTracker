using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;

namespace FitnessTracker.Tests.Plans;

public class TrainingDayTests
{
    private static readonly Exercise Press = new("press", "Schulterdrücken");
    private static readonly Exercise Squat = new("squat", "Kniebeuge");
    private static readonly Exercise Plank = new("plank", "Plank") { CountingMode = CountingMode.Seconds };
    private static readonly TrainingDay Day = new("push", "Push-Day");

    [Fact]
    public void AC101_added_exercise_starts_with_three_sets_of_ten_repetitions_or_thirty_seconds()
    {
        var day = Day.Add(Press).Add(Plank);

        Assert.Equal(
            [new PlannedExercise(new("press", 3, 10)), new PlannedExercise(new("plank", 3, 30))],
            day.Exercises);
    }

    [Fact]
    public void AC101_main_and_substitute_exercise_keep_separate_values()
    {
        var day = Day.Add(Press).SetSubstitute("press", Plank)
            .Change(new("press", 4, 8))
            .Change(new("plank", 2, 45));

        Assert.Equal(
            new PlannedExercise(new("press", 4, 8), new("plank", 2, 45)),
            Assert.Single(day.Exercises));
    }

    [Fact]
    public void AC101_exercise_and_substitute_can_be_removed()
    {
        var day = Day.Add(Press).SetSubstitute("press", Plank).Add(Squat);

        Assert.Null(day.RemoveSubstitute("press").Exercises[0].Substitute);
        Assert.Equal("squat", Assert.Single(day.Remove("press").Exercises).Main.ExerciseId);
    }

    [Fact]
    public void AC104_exercise_occurs_only_once_per_day_as_main_or_substitute()
    {
        var day = Day.Add(Press).SetSubstitute("press", Plank).Add(Squat);

        Assert.All(["press", "plank", "squat"], id => Assert.True(day.Contains(id)));
        Assert.Throws<ArgumentException>(() => day.Add(Press));
        Assert.Throws<ArgumentException>(() => day.Add(Plank));
        Assert.Throws<ArgumentException>(() => day.SetSubstitute("squat", Press));
        Assert.Throws<ArgumentException>(() => day.SetSubstitute("squat", Squat));
    }

    [Theory]
    [InlineData("1", true, 1)]
    [InlineData(" 12 ", true, 12)]
    [InlineData("0", false, 0)]
    [InlineData("-3", false, 0)]
    [InlineData("2,5", false, 0)]
    [InlineData("1.000", false, 0)]
    [InlineData("abc", false, 0)]
    [InlineData("", false, 0)]
    [InlineData(null, false, 0)]
    public void AC039_only_whole_numbers_from_one_are_valid(string? text, bool isValid, int expected)
    {
        Assert.Equal(isValid, PositiveNumber.TryParse(text, out var value));
        Assert.Equal(expected, value);
    }

    [Fact]
    public void AC104_AC039_day_with_duplicate_exercise_or_invalid_value_is_not_saved()
    {
        AssertRejected(DayProblem.DuplicateExercise, new(new("press", 3, 10)), new(new("squat", 3, 10), new("press", 3, 10)));
        AssertRejected(DayProblem.InvalidTarget, new PlannedExercise(new("press", 0, 10)));
        AssertRejected(DayProblem.InvalidTarget, new PlannedExercise(new("press", 3, 10), new("squat", 3, 0)));
    }

    private static void AssertRejected(DayProblem expected, params PlannedExercise[] exercises)
    {
        var day = Day with { Exercises = exercises };

        Assert.Equal(expected, TrainingDays.Empty.Check(day));
        Assert.Throws<ArgumentException>(() => TrainingDays.Empty.Save(day));
    }

    [Fact]
    public void AC102_name_must_not_be_empty_or_taken_in_any_case()
    {
        var days = TrainingDays.Empty.Save(Day);

        Assert.Equal(DayProblem.NameMissing, days.Check(new("new", " ")));
        Assert.Equal(DayProblem.DuplicateName, days.Check(new("new", " push-day ")));
        Assert.Equal(DayProblem.None, days.Check(Day with { Name = "PUSH-DAY" }));
        Assert.Throws<ArgumentException>(() => days.Save(new("new", "Push-Day")));
    }

    [Fact]
    public void AC103_exercises_can_be_reordered()
    {
        var day = Day.Add(Press).Add(Plank).Add(Squat);

        Assert.Equal(["plank", "press", "squat"], Ids(day.MoveUp("plank")));
        Assert.Equal(["press", "squat", "plank"], Ids(day.MoveDown("plank")));
        Assert.Equal(["press", "plank", "squat"], Ids(day.MoveUp("press")));
        Assert.Equal(["press", "plank", "squat"], Ids(day.MoveDown("squat")));
    }

    private static IEnumerable<string> Ids(TrainingDay day) => day.Exercises.Select(planned => planned.Main.ExerciseId);
}
