using FitnessTracker.Domain;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Domain.Trainings;

namespace FitnessTracker.Tests.Trainings;

public class StartTrainingTests
{
    private static readonly DateOnly Today = new(2027, 1, 15);

    private static readonly ExerciseLibrary Library = new(
        [
            new Exercise("press", "Schulterdrücken"),
            new Exercise("plank", "Plank") { CountingMode = CountingMode.Seconds },
            new Exercise("squat", "Kniebeuge"),
        ],
        SavedExercises.Empty);

    [Fact]
    public void AC029_training_contains_exactly_the_main_exercises_of_the_day_in_plan_order()
    {
        var data = DataWith(new(new("press", 3, 10), new("squat", 3, 12)), new(new("plank", 2, 45)));

        var training = Start(data);

        Assert.Equal(("winter", "push", "Push-Day", Today), (training.PlanId, training.DayId, training.DayName, training.Date));
        Assert.Equal(["Schulterdrücken", "Plank"], training.Exercises.Select(exercise => exercise.Name));
        Assert.Equal(
            [CountingMode.Repetitions, CountingMode.Seconds],
            training.Exercises.Select(exercise => exercise.CountingMode));
        Assert.All(training.Exercises, exercise => Assert.False(exercise.IsDone));
    }

    [Fact]
    public void AC011_without_history_plan_values_are_used_and_weights_stay_empty()
    {
        var exercise = Assert.Single(Start(DataWith(new PlannedExercise(new("press", 3, 8)))).Exercises);

        Assert.Equal([new(8, null), new(8, null), new(8, null)], exercise.Sets);
        Assert.Null(exercise.Note);
    }

    [Theory]
    [InlineData(2, "20 22.5")]
    [InlineData(3, "20 22.5 25")]
    [InlineData(4, "20 22.5 25 25")]
    public void AC011_weights_come_set_by_set_from_the_last_training(int plannedSets, string expected)
    {
        var data = DataWith(new PlannedExercise(new("press", plannedSets, 10))) with
        {
            FinishedTrainings = [Finished(Today.AddDays(-2), isDone: true, 20, 22.5m, 25)],
        };

        AssertWeights(expected, data);
        Assert.All(Start(data).Exercises[0].Sets, set => Assert.Equal(10, set.Amount));
    }

    [Fact]
    public void AC011_latest_training_date_decides_even_from_another_plan()
    {
        var data = DataWith(new PlannedExercise(new("press", 1, 10))) with
        {
            FinishedTrainings =
            [
                Finished(Today.AddDays(-1), isDone: true, 30) with { PlanId = "autumn" },
                Finished(Today.AddDays(-5), isDone: true, 20),
            ],
        };

        AssertWeights("30", data);
    }

    [Fact]
    public void AC011_on_the_same_date_the_later_entry_decides()
    {
        var data = DataWith(new PlannedExercise(new("press", 1, 10))) with
        {
            FinishedTrainings = [Finished(Today, isDone: true, 20), Finished(Today, isDone: true, 25)],
        };

        AssertWeights("25", data);
    }

    [Fact]
    public void AC011_exercises_that_were_not_done_are_ignored()
    {
        var data = DataWith(new PlannedExercise(new("press", 1, 10))) with
        {
            FinishedTrainings =
            [
                Finished(Today.AddDays(-5), isDone: true, 20),
                Finished(Today.AddDays(-1), isDone: false, 99),
            ],
        };

        AssertWeights("20", data);
    }

    [Fact]
    public void AC105_day_change_applies_to_the_next_training_only()
    {
        var before = DataWith(new PlannedExercise(new("press", 3, 10))) with
        {
            FinishedTrainings = [Finished(Today.AddDays(-2), isDone: true, 20)],
        };
        var running = before.StartTraining("push", Library, Today);

        var changed = running with
        {
            TrainingDays = DataWith(new PlannedExercise(new("press", 5, 6))).TrainingDays,
        };

        Assert.Equal(3, changed.RunningTraining!.Exercises[0].Sets.Count);
        Assert.Equal(before.FinishedTrainings, changed.FinishedTrainings);
        Assert.Equal(5, Start(changed with { RunningTraining = null }).Exercises[0].Sets.Count);
    }

    [Theory]
    [InlineData(3, 10, 12, "12 11 10")]
    [InlineData(4, 10, 12, "12 11 10 10")]
    [InlineData(3, 11, 11, "11 11 11")]
    [InlineData(3, 6, 8, "8 8 8")]
    [InlineData(3, 12, 20, "12 12 12")]
    public void AC142_with_a_range_amounts_come_from_the_last_training_within_the_range(int sets, int min, int max, string expected)
    {
        var last = Finished(Today.AddDays(-2), isDone: true, 20);
        var data = DataWith(new PlannedExercise(new("press", sets, min) { MaxAmount = max })) with
        {
            FinishedTrainings = [last with { Exercises = [last.Exercises[0] with { Sets = [new(12, 20), new(11, 20), new(10, 20)] }] }],
        };

        var exercise = Start(data).Exercises[0];

        Assert.Equal(expected, string.Join(" ", exercise.Sets.Select(set => set.Amount)));
        Assert.All(exercise.Sets, set => Assert.Equal(20, set.Weight));
        Assert.Equal(new AmountRange(min, max), exercise.Target);
    }

    [Fact]
    public void AC142_with_a_range_the_lower_limit_is_used_without_a_matching_unit()
    {
        var last = Finished(Today.AddDays(-2), isDone: true, 20);
        var data = DataWith(
            new PlannedExercise(new("press", 2, 10) { MaxAmount = 12 }, new("squat", 2, 12) { MaxAmount = 20 }),
            new PlannedExercise(new("plank", 1, 30) { MaxAmount = 60 })) with
        {
            FinishedTrainings = [last with { Exercises = [new("plank", "Plank", CountingMode.Repetitions, [new(50, null)]) { IsDone = true }] }],
        };

        var exercises = Start(data).Exercises;

        Assert.Equal([10, 10], exercises[0].Sets.Select(set => set.Amount));
        Assert.Equal([12, 12], exercises[0].Alternative!.Sets.Select(set => set.Amount));
        Assert.Equal(new AmountRange(12, 20), exercises[0].Alternative!.Target);
        Assert.Equal(30, exercises[1].Sets[0].Amount);
    }

    [Fact]
    public void AC017_second_training_cannot_be_started()
    {
        var data = DataWith(new PlannedExercise(new("press", 3, 10))).StartTraining("push", Library, Today);

        Assert.Throws<InvalidOperationException>(() => data.StartTraining("push", Library, Today));
    }

    [Fact]
    public void AC031_AC033_day_without_exercises_or_without_active_plan_cannot_be_started()
    {
        Assert.Throws<InvalidOperationException>(() => DataWith().StartTraining("push", Library, Today));
        Assert.Throws<InvalidOperationException>(() =>
            DataWith(new PlannedExercise(new("press", 3, 10))).StartTraining("push", Library, new(2027, 3, 2)));
    }

    private static RunningTraining Start(AppData data) => data.StartTraining("push", Library, Today).RunningTraining!;

    private static void AssertWeights(string expected, AppData data)
    {
        var weights = Start(data).Exercises[0].Sets.Select(set => set.Weight);

        Assert.Equal(expected.Split(' ').Select(text => (decimal?)decimal.Parse(text, System.Globalization.CultureInfo.InvariantCulture)), weights);
    }

    private static FinishedTraining Finished(DateOnly date, bool isDone, params decimal[] weights) =>
        new("winter", "push", date)
        {
            Exercises =
            [
                new("press", "Schulterdrücken", CountingMode.Repetitions, [.. weights.Select(weight => new TrainingSet(7, weight))])
                {
                    IsDone = isDone,
                },
            ],
        };

    private static AppData DataWith(params PlannedExercise[] exercises) => AppData.Empty with
    {
        TrainingPlans = new(
        [
            new(
                "winter",
                "Winter",
                new(2027, 1, 1),
                new(2027, 3, 1),
                WeeklyGoals.Default,
                ["push"]),
        ]),
        TrainingDays = new([new("push", "Push-Day") { Exercises = exercises }]),
    };
}
