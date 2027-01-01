using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Trainings;

namespace FitnessTracker.Tests.History;

public class ExerciseHistoryTests
{
    private static readonly DateOnly Monday = new(2027, 1, 11);

    [Fact]
    public void AC110_AC125_units_are_the_done_ones_of_all_days_newest_first()
    {
        var history = new TrainingHistory(
        [
            Training(Monday, Press(20)),
            Training(Monday.AddDays(4), Press(30)) with { PlanId = "other", DayId = "full" },
            Training(Monday.AddDays(2), Press(25)),
            Training(Monday.AddDays(5), Press(99) with { IsDone = false }),
            Training(Monday.AddDays(4), Press(35)),
        ]);

        Assert.Equal([35, 30, 25, 20], history.Units("press").Select(unit => unit.Exercise.Sets[0].Weight));
        Assert.Equal(Monday.AddDays(4), history.Units("press")[0].Date);
        Assert.Empty(history.Units("dips"));
    }

    [Fact]
    public void AC121_hint_stays_until_there_is_a_newer_note()
    {
        FinishedTraining[] trainings =
        [
            Training(Monday, Press(20) with { Note = "höheres Gewicht" }),
            Training(Monday.AddDays(2), Press(25)),
        ];

        Assert.Equal(new ExerciseHint(Monday, "höheres Gewicht"), new TrainingHistory(trainings).Hint("press"));

        var newer = Training(Monday.AddDays(3), Press(25) with { Note = "Schulter zwickt", IsDone = false });
        Assert.Equal(
            new ExerciseHint(Monday.AddDays(3), "Schulter zwickt"),
            new TrainingHistory([newer, .. trainings]).Hint("press"));
        Assert.Null(new TrainingHistory(trainings).Hint("dips"));
    }

    [Fact]
    public void AC125_total_weight_is_weight_times_repetitions_over_all_sets()
    {
        Assert.Equal(675, Press(20, 22.5m, 25).TotalWeight);
        Assert.Equal(200, Press(20, null).TotalWeight);
        Assert.Null(Press(null, null).TotalWeight);
        Assert.Null((Press(20) with { CountingMode = CountingMode.Seconds }).TotalWeight);
    }

    private static TrainingExercise Press(params decimal?[] weights) =>
        new("press", "Bankdrücken", CountingMode.Repetitions, [.. weights.Select(weight => new TrainingSet(10, weight))])
        {
            IsDone = true,
        };

    private static FinishedTraining Training(DateOnly date, params TrainingExercise[] exercises) =>
        new("winter", "push", date) { Exercises = exercises };
}
