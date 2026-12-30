using System.Text.Json;
using System.Text.Json.Serialization;
using FitnessTracker.Domain;
using Microsoft.JSInterop;

namespace FitnessTracker.Storage;

public sealed class IndexedDbAppDataStore(IJSRuntime js) : IAppDataStore
{
    private const string ModulePath = "./_content/FitnessTracker.Storage/document-store.js";
    private const string DataKey = "data";

    private static readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    public async Task<AppData> LoadAsync()
    {
        await using var module = await ImportModuleAsync();
        var json = await module.InvokeAsync<string?>("read", DataKey);
        return json is null ? AppData.Empty : JsonSerializer.Deserialize<AppData>(json, _jsonOptions)!;
    }

    public async Task SaveAsync(AppData data)
    {
        await using var module = await ImportModuleAsync();
        await module.InvokeVoidAsync("write", DataKey, JsonSerializer.Serialize(data, _jsonOptions));
    }

    private ValueTask<IJSObjectReference> ImportModuleAsync() =>
        js.InvokeAsync<IJSObjectReference>("import", ModulePath);
}
