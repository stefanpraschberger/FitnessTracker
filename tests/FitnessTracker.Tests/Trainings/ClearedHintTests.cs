using FitnessTracker.Domain;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Trainings;

namespace FitnessTracker.Tests.Trainings;

public class ClearedHintTests
{
    private static readonly DateOnly Today = new(2027, 1, 15);

    [Fact]
    public void AC314_cleared_hint_stays_hidden_and_the_note_stays_in_the_history()
    {
        var data = With(Done("a", 4, "alt"), Done("b", 8, "neu"), Done("c", 10, null));

        var cleared = data.ClearHint("press", Today);

        Assert.Null(cleared.HistoryFor(Today, Today).Hint("press"));
        Assert.Equal([null, "neu", "alt"], cleared.HistoryFor(Today, Today).Units("press").Select(unit => unit.Exercise.Note));
        Assert.Null(cleared.DeleteFinishedTraining("b").HistoryFor(Today, Today).Hint("press"));
        Assert.Equal("andere", cleared.HistoryFor(Today, Today).Hint("row")!.Note);
    }

    [Theory]
    [InlineData(8)]
    [InlineData(12)]
    public void AC314_a_newer_note_becomes_a_hint_again_and_can_be_cleared(int day)
    {
        var data = With(Done("b", 8, "alt")).ClearHint("press", Today);

        var newer = data with { FinishedTrainings = [.. data.FinishedTrainings, Done("d", day, "neu")] };

        Assert.Equal("neu", newer.HistoryFor(Today, Today).Hint("press")!.Note);
        var again = newer.ClearHint("press", Today);
        Assert.Null(again.HistoryFor(Today, Today).Hint("press"));
        Assert.Single(again.ClearedHints!);
    }

    [Fact]
    public void AC314_clearing_without_a_hint_changes_nothing()
    {
        var data = With(Done("c", 10, null));

        Assert.Same(data, data.ClearHint("press", Today));
    }

    private static AppData With(params FinishedTraining[] trainings) => AppData.Empty with
    {
        FinishedTrainings = trainings,
        RunningTraining = new("winter", "push", "Push-Day", Today, []),
    };

    private static FinishedTraining Done(string id, int day, string? note) => new("winter", "push", new(2027, 1, day))
    {
        Id = id,
        Exercises =
        [
            new("press", "Press", CountingMode.Repetitions, [new(10, 20)]) { IsDone = true, Note = note },
            new("row", "Row", CountingMode.Repetitions, [new(10, 20)]) { IsDone = true, Note = "andere" },
        ],
    };
}
