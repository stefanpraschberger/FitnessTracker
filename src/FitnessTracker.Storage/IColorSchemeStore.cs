namespace FitnessTracker.Storage;

public interface IColorSchemeStore
{
    Task<string?> LoadAsync();

    Task SaveAsync(string choice);
}
