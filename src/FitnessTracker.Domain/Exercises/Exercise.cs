namespace FitnessTracker.Domain.Exercises;

public enum CountingMode
{
    Repetitions,
    Seconds,
}

public sealed record Exercise(Guid Id, string Name)
{
    public CountingMode CountingMode { get; init; } = CountingMode.Repetitions;

    public string? Description { get; init; }
}
