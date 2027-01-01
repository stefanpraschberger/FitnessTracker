using System.Text.Json;
using System.Text.Json.Nodes;
using FitnessTracker.Domain;
using Microsoft.JSInterop;

namespace FitnessTracker.Storage;

public sealed class IndexedDbAppDataStore(IJSRuntime js) : IAppDataStore
{
    private const string ModulePath = "./_content/FitnessTracker.Storage/document-store.js";
    private const string DataKey = "data";

    private readonly SemaphoreSlim _loading = new(1, 1);

    public async Task<AppData> LoadAsync()
    {
        await _loading.WaitAsync();
        try
        {
            return await ReadAsync();
        }
        finally
        {
            _loading.Release();
        }
    }

    public async Task SaveAsync(AppData data)
    {
        await using var module = await ImportModuleAsync();
        await module.InvokeVoidAsync("write", DataKey, JsonSerializer.Serialize(data, StoredJson.Options));
    }

    private async Task<AppData> ReadAsync()
    {
        await using var module = await ImportModuleAsync();
        var json = await module.InvokeAsync<string?>("read", DataKey);
        if (json is null)
        {
            return AppData.Empty;
        }

        var document = JsonNode.Parse(json)!.AsObject();
        if (!OldData.IsOld(document))
        {
            return document.Deserialize<AppData>(StoredJson.Options)!;
        }

        var data = OldData.WithoutPlansAndTrainings(document);
        try
        {
            await SaveAsync(data);
        }
        catch (JSException exception)
        {
            Console.Error.WriteLine($"Old plans and trainings could not be removed yet: {exception.Message}");
        }

        return data;
    }

    private ValueTask<IJSObjectReference> ImportModuleAsync() =>
        js.InvokeAsync<IJSObjectReference>("import", ModulePath);
}
