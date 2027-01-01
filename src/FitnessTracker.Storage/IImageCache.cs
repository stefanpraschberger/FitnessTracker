namespace FitnessTracker.Storage;

public interface IImageCache
{
    Task KeepAsync(IReadOnlyList<string> urls);
}
