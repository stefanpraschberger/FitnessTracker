using FitnessTracker.Domain;
using FitnessTracker.Storage;

namespace FitnessTracker.Tests;

public sealed class InMemoryAppDataStore : IAppDataStore
{
    public AppData Data { get; private set; } = AppData.Empty;

    public Task<AppData> LoadAsync() => Task.FromResult(Data);

    public bool FailsOnSave { get; set; }

    public Task SaveAsync(AppData data)
    {
        if (FailsOnSave)
        {
            return Task.FromException(new IOException("Storage is full."));
        }

        Data = data;
        return Task.CompletedTask;
    }
}
