namespace FitnessTracker.Storage;

public interface IAppResume
{
    Task<IAsyncDisposable> SubscribeAsync(Func<Task> resumed);
}
