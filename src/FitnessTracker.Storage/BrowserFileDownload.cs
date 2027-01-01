using Microsoft.JSInterop;

namespace FitnessTracker.Storage;

public sealed class BrowserFileDownload(IJSRuntime js) : IFileDownload
{
    private const string ModulePath = "./_content/FitnessTracker.Storage/file-download.js";

    public async Task SaveAsync(string fileName, string content)
    {
        await using var module = await js.InvokeAsync<IJSObjectReference>("import", ModulePath);
        await module.InvokeVoidAsync("download", fileName, content);
    }
}
