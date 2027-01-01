using System.Globalization;
using FitnessTracker.App;
using FitnessTracker.App.Catalog;
using FitnessTracker.Storage;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<BrowserStorage>();
builder.Services.AddScoped<IImageCache, BrowserImageCache>();
builder.Services.AddScoped<IndexedDbAppDataStore>();
builder.Services.AddScoped(services => new ImageKeepingDataStore(
    services.GetRequiredService<IndexedDbAppDataStore>(),
    services.GetRequiredService<IExerciseCatalog>(),
    services.GetRequiredService<IImageCache>()));
builder.Services.AddScoped<IAppDataStore>(services => services.GetRequiredService<ImageKeepingDataStore>());
builder.Services.AddScoped<IExerciseCatalog, HttpExerciseCatalog>();
builder.Services.AddScoped<IFileDownload, BrowserFileDownload>();
builder.Services.AddScoped<IAppResume, BrowserAppResume>();

var german = new CultureInfo("de-DE");
CultureInfo.DefaultThreadCurrentCulture = german;
CultureInfo.DefaultThreadCurrentUICulture = german;

var host = builder.Build();
await host.Services.GetRequiredService<BrowserStorage>().RequestPersistenceAsync();
_ = KeepPlanImagesAsync(host.Services);
await host.RunAsync();

static async Task KeepPlanImagesAsync(IServiceProvider services)
{
    var store = services.GetRequiredService<ImageKeepingDataStore>();
    await store.KeepImagesAsync(await store.LoadAsync());
}
