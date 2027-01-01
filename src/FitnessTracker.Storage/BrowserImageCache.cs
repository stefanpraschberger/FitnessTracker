using Microsoft.JSInterop;

namespace FitnessTracker.Storage;

public sealed class BrowserImageCache(IJSRuntime js) : IImageCache
{
    private const string ModulePath = "./_content/FitnessTracker.Storage/image-cache.js";

    public async Task KeepAsync(IReadOnlyList<string> urls)
    {
        await using var module = await js.InvokeAsync<IJSObjectReference>("import", ModulePath);
        await module.InvokeVoidAsync("keep", urls);
    }
}
