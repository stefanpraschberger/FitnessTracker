using FitnessTracker.Domain;
using FitnessTracker.Storage;

namespace FitnessTracker.Tests;

public sealed class InMemoryAppDataStore : IAppDataStore
{
    public AppData Data { get; private set; } = AppData.Empty;

    public Task<AppData> LoadAsync() => Task.FromResult(Data);

    public Task SaveAsync(AppData data)
    {
        Data = data;
        return Task.CompletedTask;
    }
}
