using Microsoft.JSInterop;

namespace FitnessTracker.Storage;

public sealed class BrowserStorage(IJSRuntime js)
{
    private const string ModulePath = "./_content/FitnessTracker.Storage/browser-storage.js";

    public async Task<bool> RequestPersistenceAsync()
    {
        await using var module = await js.InvokeAsync<IJSObjectReference>("import", ModulePath);
        return await module.InvokeAsync<bool>("requestPersistence");
    }
}
