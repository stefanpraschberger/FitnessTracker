namespace FitnessTracker.Domain.Trainings;

public sealed record ExerciseUnit(DateOnly Date, TrainingExercise Exercise);

public sealed record ExerciseHint(DateOnly Date, string Note);

public sealed class TrainingHistory(
    IReadOnlyList<FinishedTraining> finished, IReadOnlyList<ClearedHint>? clearedHints = null)
{
    public static TrainingHistory Empty { get; } = new([]);

    public TrainingExercise? LastDone(string exerciseId) => Units(exerciseId).FirstOrDefault()?.Exercise;

    public IReadOnlyList<ExerciseUnit> Units(string exerciseId) =>
        [.. NewestFirst(exerciseId).Where(unit => unit.Exercise.IsDone)];

    public ExerciseHint? Hint(string exerciseId) =>
        NewestNote(exerciseId) is var (training, note) && !IsCleared(exerciseId, training) ? new(training.Date, note) : null;

    public ClearedHint? ShownHint(string exerciseId) =>
        NewestNote(exerciseId) is var (training, _) && !IsCleared(exerciseId, training)
            ? new(exerciseId, training.Id, training.Date)
            : null;

    public IReadOnlyList<TrainingSet> PrefillSets(string exerciseId, int sets, int amount)
    {
        var last = LastDone(exerciseId)?.Sets ?? [];
        return [.. Enumerable.Range(0, sets)
            .Select(index => new TrainingSet(amount, last.ElementAtOrDefault(index)?.Weight ?? WeightOfLast(last, index)))];
    }

    private static decimal? WeightOfLast(IReadOnlyList<TrainingSet> sets, int index) =>
        index < sets.Count ? null : sets.LastOrDefault()?.Weight;

    private (FinishedTraining Training, string Note)? NewestNote(string exerciseId) => NewestFirst()
        .SelectMany(training => training.Exercises
            .Where(exercise => exercise.ExerciseId == exerciseId && exercise.Note is not null)
            .Select(exercise => ((FinishedTraining, string)?)(training, exercise.Note!)))
        .FirstOrDefault();

    private bool IsCleared(string exerciseId, FinishedTraining training) => clearedHints?.Any(hint =>
        hint.ExerciseId == exerciseId && (hint.TrainingId == training.Id || training.Date < hint.Date)) == true;

    private IEnumerable<FinishedTraining> NewestFirst() => finished.Reverse().OrderByDescending(training => training.Date);

    private IEnumerable<ExerciseUnit> NewestFirst(string exerciseId) => NewestFirst()
        .SelectMany(training => training.Exercises
            .Where(exercise => exercise.ExerciseId == exerciseId)
            .Select(exercise => new ExerciseUnit(training.Date, exercise)));
}
