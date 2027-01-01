namespace FitnessTracker.Domain.Trainings;

public sealed record FinishedTraining(string PlanId, string DayId, DateOnly Date)
{
    public string Id { get; init; } = Guid.NewGuid().ToString();

    public string DayName { get; init; } = "";

    public IReadOnlyList<TrainingExercise> Exercises { get; init; } = [];

    public bool HasDoneExercise() => Exercises.Any(exercise => exercise.IsDone);
}
