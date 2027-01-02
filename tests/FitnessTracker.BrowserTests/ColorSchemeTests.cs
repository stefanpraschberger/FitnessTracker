using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

[Collection(PublishedAppCollection.Name)]
public class ColorSchemeTests(PublishedApp app)
{
    private const string StorageKey = "fitness-tracker.color-scheme";

    private static readonly DateTime Now = new(2027, 1, 15, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task AC401_AC402_AC404_choice_applies_without_reload_and_ignores_the_device_once_set()
    {
        await using var context = await app.Browser.NewContextAsync(new() { ColorScheme = ColorScheme.Light });
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await page.Clock.SetFixedTimeAsync(Now);
        await page.GotoAsync($"{server.Url}uebungen");
        await page.Locator("#exercise-search").FillAsync("plank");

        await page.GetByRole(AriaRole.Radio, new() { Name = "Dunkel", Exact = true }).CheckAsync();

        await Assertions.Expect(page.Locator("html")).ToHaveAttributeAsync("data-bs-theme", "dark");
        await Assertions.Expect(page.Locator("#exercise-search")).ToHaveValueAsync("plank");
        await Assertions.Expect(page.GetByRole(AriaRole.Radio, new() { Name = "Dunkel", Exact = true })).ToBeCheckedAsync();

        await page.EmulateMediaAsync(new() { ColorScheme = ColorScheme.Light });
        await Assertions.Expect(page.Locator("html")).ToHaveAttributeAsync("data-bs-theme", "dark");

        await page.GetByRole(AriaRole.Radio, new() { Name = "Wie das Gerät", Exact = true }).CheckAsync();
        await Assertions.Expect(page.Locator("html")).ToHaveAttributeAsync("data-bs-theme", "light");
    }

    [Fact]
    public async Task AC405_saved_choice_is_kept_after_restart_without_network()
    {
        await using var context = await app.Browser.NewContextAsync(new() { ColorScheme = ColorScheme.Light });
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await page.Clock.SetFixedTimeAsync(Now);
        await page.GotoAsync(server.Url);
        await page.EvaluateAsync("() => navigator.serviceWorker.ready.then(() => true)");

        await page.GetByRole(AriaRole.Radio, new() { Name = "Dunkel", Exact = true }).CheckAsync();
        await page.WaitForFunctionAsync($"() => localStorage.getItem('{StorageKey}') === 'dark'");
        await context.SetOfflineAsync(true);
        await page.ReloadAsync();

        await Assertions.Expect(page.Locator("html")).ToHaveAttributeAsync("data-bs-theme", "dark");
        await Assertions.Expect(page.GetByRole(AriaRole.Radio, new() { Name = "Dunkel", Exact = true })).ToBeCheckedAsync();
    }

    [Fact]
    public async Task AC407_blocked_storage_applies_the_choice_without_an_error()
    {
        await using var context = await app.Browser.NewContextAsync(new() { ColorScheme = ColorScheme.Light });
        context.SetDefaultTimeout(5000);
        await context.AddInitScriptAsync("Object.defineProperty(window, 'localStorage', { get() { throw new Error('blocked'); } });");
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await page.Clock.SetFixedTimeAsync(Now);
        await page.GotoAsync(server.Url);

        await page.GetByRole(AriaRole.Radio, new() { Name = "Dunkel", Exact = true }).CheckAsync();

        await Assertions.Expect(page.Locator("html")).ToHaveAttributeAsync("data-bs-theme", "dark");
        await Assertions.Expect(page.GetByRole(AriaRole.Radio, new() { Name = "Dunkel", Exact = true })).ToBeCheckedAsync();
        await Assertions.Expect(page.GetByRole(AriaRole.Alert)).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task AC413_open_menu_with_the_choice_fits_into_360_pixels_and_stays_open()
    {
        await using var context = await app.Browser.NewContextAsync(new()
        {
            ColorScheme = ColorScheme.Light,
            ViewportSize = new() { Width = 360, Height = 740 },
        });
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await page.Clock.SetFixedTimeAsync(Now);
        await page.GotoAsync(server.Url);

        await page.GetByTitle("Navigation").ClickAsync();
        await page.GetByRole(AriaRole.Radio, new() { Name = "Dunkel", Exact = true }).CheckAsync();

        await Assertions.Expect(page.GetByRole(AriaRole.Radio, new() { Name = "Dunkel", Exact = true })).ToBeVisibleAsync();
        var width = await page.EvaluateAsync<int>("() => document.documentElement.scrollWidth");
        Assert.True(width <= 360, $"menu is {width} pixels wide");
    }
}
