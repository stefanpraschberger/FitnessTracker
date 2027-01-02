namespace FitnessTracker.Domain.Trainings;

public sealed record ClearedHint(string ExerciseId, string TrainingId, DateOnly Date);
