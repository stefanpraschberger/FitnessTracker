namespace FitnessTracker.Domain.Trainings;

public sealed record FinishedTraining(string PlanId, string DayId, DateOnly Date)
{
    public IReadOnlyList<TrainingExercise> Exercises { get; init; } = [];
}
