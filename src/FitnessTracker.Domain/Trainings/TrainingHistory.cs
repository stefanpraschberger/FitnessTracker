namespace FitnessTracker.Domain.Trainings;

public sealed class TrainingHistory(IReadOnlyList<FinishedTraining> finished)
{
    public TrainingExercise? LastDone(string exerciseId) => finished
        .OrderBy(training => training.Date)
        .SelectMany(training => training.Exercises)
        .LastOrDefault(exercise => exercise.IsDone && exercise.ExerciseId == exerciseId);

    public IReadOnlyList<TrainingSet> PrefillSets(string exerciseId, int sets, int amount)
    {
        var last = LastDone(exerciseId)?.Sets ?? [];
        return [.. Enumerable.Range(0, sets)
            .Select(index => new TrainingSet(amount, last.ElementAtOrDefault(index)?.Weight ?? WeightOfLast(last, index)))];
    }

    private static decimal? WeightOfLast(IReadOnlyList<TrainingSet> sets, int index) =>
        index < sets.Count ? null : sets.LastOrDefault()?.Weight;
}
