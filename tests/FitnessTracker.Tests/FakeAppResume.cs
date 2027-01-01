using FitnessTracker.Storage;

namespace FitnessTracker.Tests;

public sealed class FakeAppResume : IAppResume, IAsyncDisposable
{
    private Func<Task>? _resumed;

    public bool IsSubscribed => _resumed is not null;

    public Task<IAsyncDisposable> SubscribeAsync(Func<Task> resumed)
    {
        _resumed = resumed;
        return Task.FromResult<IAsyncDisposable>(this);
    }

    public Task ResumeAsync() => _resumed?.Invoke() ?? Task.CompletedTask;

    public ValueTask DisposeAsync()
    {
        _resumed = null;
        return ValueTask.CompletedTask;
    }
}
