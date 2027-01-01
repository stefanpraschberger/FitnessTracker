using Microsoft.JSInterop;

namespace FitnessTracker.Storage;

public sealed class BrowserAppResume(IJSRuntime js) : IAppResume
{
    private const string ModulePath = "./_content/FitnessTracker.Storage/app-resume.js";

    public async Task<IAsyncDisposable> SubscribeAsync(Func<Task> resumed)
    {
        await using var module = await js.InvokeAsync<IJSObjectReference>("import", ModulePath);
        var subscription = new Subscription(resumed);
        await subscription.StartAsync(module);
        return subscription;
    }

    private sealed class Subscription : IAsyncDisposable
    {
        private readonly Func<Task> _resumed;
        private readonly DotNetObjectReference<Subscription> _reference;
        private IJSObjectReference? _listener;

        public Subscription(Func<Task> resumed)
        {
            _resumed = resumed;
            _reference = DotNetObjectReference.Create(this);
        }

        public async Task StartAsync(IJSObjectReference module) =>
            _listener = await module.InvokeAsync<IJSObjectReference>("subscribe", _reference);

        [JSInvokable]
        public Task ResumedAsync() => _resumed();

        public async ValueTask DisposeAsync()
        {
            if (_listener is not null)
            {
                await _listener.InvokeVoidAsync("stop");
                await _listener.DisposeAsync();
            }

            _reference.Dispose();
        }
    }
}
