using System.Globalization;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Trainings;

namespace FitnessTracker.Tests.Trainings;

public class WorksheetTests
{
    private static readonly TrainingExercise Press = new(
        "press",
        "Schulterdrücken",
        CountingMode.Repetitions,
        [new(10, 20), new(10, 22.5m), new(8, 25)])
    {
        Comment = "langsam",
        IsDone = true,
    };

    [Fact]
    public void AC013_added_set_copies_the_last_one_and_removing_drops_the_last_one()
    {
        Assert.Equal([new(10, 20), new(10, 22.5m), new(8, 25), new(8, 25)], Press.AddSet().Sets);
        Assert.Equal([new(10, 20), new(10, 22.5m)], Press.RemoveSet().Sets);
    }

    [Fact]
    public void AC013_AC039_last_remaining_set_cannot_be_removed()
    {
        var single = Press.RemoveSet().RemoveSet();

        Assert.Equal([new(10, 20)], single.RemoveSet().Sets);
    }

    [Fact]
    public void AC013_AC014_only_the_changed_value_of_one_set_changes()
    {
        Assert.Equal([new(10, 20), new(10, 24), new(8, 25)], Press.ChangeWeight(1, 24).Sets);
        Assert.Equal([new(10, 20), new(10, null), new(8, 25)], Press.ChangeWeight(1, null).Sets);
        Assert.Equal([new(10, 20), new(10, 22.5m), new(7, 25)], Press.ChangeAmount(2, 7).Sets);
    }

    [Fact]
    public void AC040_changing_values_keeps_the_exercise_done()
    {
        TrainingExercise[] changes =
            [Press.AddSet(), Press.RemoveSet(), Press.ChangeWeight(0, 30), Press.ChangeAmount(0, 5)];

        Assert.All(changes, exercise => Assert.True(exercise.IsDone));
    }

    [Fact]
    public void AC013_change_affects_only_one_exercise_of_the_training()
    {
        var plank = new TrainingExercise("plank", "Plank", CountingMode.Seconds, [new(45, null)]);
        var training = new RunningTraining("winter", "push", "Push-Day", new(2027, 1, 15), [Press, plank]);
        var changed = plank with { IsDone = true };

        Assert.Equal([Press, changed], training.Change(changed).Exercises);
    }

    [Theory]
    [InlineData("22,5", "22.5")]
    [InlineData("22.5", "22.5")]
    [InlineData(" 20 ", "20")]
    [InlineData("0", "0")]
    [InlineData("1,125", "1.125")]
    [InlineData("", null)]
    [InlineData(" ", null)]
    [InlineData(null, null)]
    public void AC039_weight_is_empty_or_at_least_zero_with_comma_or_point(string? text, string? expected)
    {
        Assert.True(WeightNumber.TryParse(text, out var weight));
        Assert.Equal(expected is null ? (decimal?)null : decimal.Parse(expected, CultureInfo.InvariantCulture), weight);
    }

    [Theory]
    [InlineData("-1")]
    [InlineData("abc")]
    [InlineData("1.000,5")]
    [InlineData("2,5,5")]
    [InlineData("20 kg")]
    public void AC039_other_weights_are_invalid(string text)
    {
        Assert.False(WeightNumber.TryParse(text, out _));
    }
}
