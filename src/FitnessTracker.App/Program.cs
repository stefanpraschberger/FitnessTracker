using FitnessTracker.App;
using FitnessTracker.Storage;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<BrowserStorage>();
builder.Services.AddScoped<IAppDataStore, IndexedDbAppDataStore>();

var host = builder.Build();
await host.Services.GetRequiredService<BrowserStorage>().RequestPersistenceAsync();
await host.RunAsync();
