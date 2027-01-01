namespace FitnessTracker.Domain.Trainings;

public sealed record ExerciseUnit(DateOnly Date, TrainingExercise Exercise);

public sealed record ExerciseHint(DateOnly Date, string Note);

public sealed class TrainingHistory(IReadOnlyList<FinishedTraining> finished)
{
    public static TrainingHistory Empty { get; } = new([]);

    public TrainingExercise? LastDone(string exerciseId) => Units(exerciseId).FirstOrDefault()?.Exercise;

    public IReadOnlyList<ExerciseUnit> Units(string exerciseId) =>
        [.. NewestFirst(exerciseId).Where(unit => unit.Exercise.IsDone)];

    public ExerciseHint? Hint(string exerciseId) => NewestFirst(exerciseId)
        .Where(unit => unit.Exercise.Note is not null)
        .Select(unit => new ExerciseHint(unit.Date, unit.Exercise.Note!))
        .FirstOrDefault();

    public IReadOnlyList<TrainingSet> PrefillSets(string exerciseId, int sets, int amount)
    {
        var last = LastDone(exerciseId)?.Sets ?? [];
        return [.. Enumerable.Range(0, sets)
            .Select(index => new TrainingSet(amount, last.ElementAtOrDefault(index)?.Weight ?? WeightOfLast(last, index)))];
    }

    private static decimal? WeightOfLast(IReadOnlyList<TrainingSet> sets, int index) =>
        index < sets.Count ? null : sets.LastOrDefault()?.Weight;

    private IEnumerable<ExerciseUnit> NewestFirst(string exerciseId) => finished
        .Reverse()
        .OrderByDescending(training => training.Date)
        .SelectMany(training => training.Exercises
            .Where(exercise => exercise.ExerciseId == exerciseId)
            .Select(exercise => new ExerciseUnit(training.Date, exercise)));
}
