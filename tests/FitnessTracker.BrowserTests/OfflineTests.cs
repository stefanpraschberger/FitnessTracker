using System.Text.Json;
using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

[Collection(PublishedAppCollection.Name)]
public class OfflineTests(PublishedApp app)
{
    [Fact]
    public async Task AC020_app_starts_without_network_after_first_load()
    {
        await using var context = await app.Browser.NewContextAsync();
        var page = await context.NewPageAsync();

        await using (var server = await StaticFileServer.StartAsync(app.WebRootPath))
        {
            await LoadForOfflineUseAsync(page, server);
        }

        await page.ReloadAsync();

        await ExpectHeadingAsync(page, "FitnessTracker");
    }

    [Fact]
    public async Task AC020_deep_link_opens_without_network_after_first_load()
    {
        await using var context = await app.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        string url;

        await using (var server = await StaticFileServer.StartAsync(app.WebRootPath))
        {
            url = server.Url;
            await LoadForOfflineUseAsync(page, server);
        }

        await page.GotoAsync($"{url}not-found");

        await ExpectHeadingAsync(page, "Seite nicht gefunden");
    }

    [Fact]
    public async Task AC020_app_requests_persistent_storage_on_start()
    {
        await using var context = await app.Browser.NewContextAsync();
        var page = await context.NewPageAsync();
        await page.AddInitScriptAsync(
            "window.persistCalls = 0; navigator.storage.persist = async () => { window.persistCalls++; return true; };");
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);

        await page.GotoAsync(server.Url);
        await ExpectHeadingAsync(page, "FitnessTracker");

        Assert.Equal(1, await page.EvaluateAsync<int>("() => window.persistCalls"));
    }

    [Fact]
    public async Task AC020_app_installs_under_its_own_name()
    {
        var manifest = await File.ReadAllTextAsync(Path.Combine(app.WebRootPath, "manifest.webmanifest"));

        var root = JsonDocument.Parse(manifest).RootElement;

        Assert.Equal("FitnessTracker", root.GetProperty("name").GetString());
        Assert.Equal("FitnessTracker", root.GetProperty("short_name").GetString());
        Assert.Equal("de", root.GetProperty("lang").GetString());
    }

    private static async Task LoadForOfflineUseAsync(IPage page, StaticFileServer server)
    {
        await page.GotoAsync(server.Url);
        await ExpectHeadingAsync(page, "FitnessTracker");
        await page.EvaluateAsync("() => navigator.serviceWorker.ready.then(() => true)");
    }

    private static Task ExpectHeadingAsync(IPage page, string name) =>
        Assertions.Expect(page.GetByRole(AriaRole.Heading, new() { Name = name })).ToBeVisibleAsync();
}
