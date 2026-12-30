using FitnessTracker.Domain;

namespace FitnessTracker.Storage;

public interface IAppDataStore
{
    Task<AppData> LoadAsync();

    Task SaveAsync(AppData data);
}
