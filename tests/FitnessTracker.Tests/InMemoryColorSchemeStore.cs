using FitnessTracker.Storage;

namespace FitnessTracker.Tests;

public sealed class InMemoryColorSchemeStore(string? choice = null) : IColorSchemeStore
{
    public string? Choice { get; private set; } = choice;

    public bool FailsOnSave { get; init; }

    public Task<string?> LoadAsync() => Task.FromResult(Choice);

    public Task SaveAsync(string choice)
    {
        if (FailsOnSave)
        {
            throw new InvalidOperationException("Speichern fehlgeschlagen.");
        }

        Choice = choice;
        return Task.CompletedTask;
    }
}
