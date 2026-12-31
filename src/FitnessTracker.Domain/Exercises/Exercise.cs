namespace FitnessTracker.Domain.Exercises;

public enum CountingMode
{
    Repetitions,
    Seconds,
}

public sealed record Exercise(string Id, string Name)
{
    public string? OriginalName { get; init; }

    public string? Description { get; init; }

    public CountingMode CountingMode { get; init; } = CountingMode.Repetitions;
}
