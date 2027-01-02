using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

[Collection(PublishedAppCollection.Name)]
public class DeviceSchemeTests(PublishedApp app)
{
    private const string StorageKey = "fitness-tracker.color-scheme";

    [Fact]
    public async Task AC403_app_follows_the_device_scheme_while_open()
    {
        await using var context = await app.Browser.NewContextAsync(new() { ColorScheme = ColorScheme.Dark });
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await page.Clock.SetFixedTimeAsync(new DateTime(2027, 1, 15, 10, 0, 0, DateTimeKind.Utc));
        await page.GotoAsync(server.Url);
        await Assertions.Expect(page.Locator("#plan-card, #week")).ToBeVisibleAsync();
        await Assertions.Expect(page.Locator("html")).ToHaveAttributeAsync("data-bs-theme", "dark");

        await page.EmulateMediaAsync(new() { ColorScheme = ColorScheme.Light });

        await Assertions.Expect(page.Locator("html")).ToHaveAttributeAsync("data-bs-theme", "light");
    }

    [Fact]
    public async Task AC406_unknown_saved_choice_falls_back_to_the_device_scheme()
    {
        await using var context = await app.Browser.NewContextAsync(new() { ColorScheme = ColorScheme.Dark });
        context.SetDefaultTimeout(5000);
        await context.AddInitScriptAsync($"localStorage.setItem('{StorageKey}', 'neon');");
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await page.Clock.SetFixedTimeAsync(new DateTime(2027, 1, 15, 10, 0, 0, DateTimeKind.Utc));

        await page.GotoAsync(server.Url);

        await Assertions.Expect(page.Locator("html")).ToHaveAttributeAsync("data-bs-theme", "dark");
    }

    [Fact]
    public async Task AC406_blocked_storage_falls_back_to_the_device_scheme()
    {
        await using var context = await app.Browser.NewContextAsync(new() { ColorScheme = ColorScheme.Light });
        context.SetDefaultTimeout(5000);
        await context.AddInitScriptAsync("Object.defineProperty(window, 'localStorage', { get() { throw new Error('blocked'); } });");
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await page.Clock.SetFixedTimeAsync(new DateTime(2027, 1, 15, 10, 0, 0, DateTimeKind.Utc));

        await page.GotoAsync(server.Url);

        await Assertions.Expect(page.Locator("html")).ToHaveAttributeAsync("data-bs-theme", "light");
    }
}
