using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

[Collection(PublishedAppCollection.Name)]
public class ImageTests(PublishedApp app)
{
    private const string FakeImageHost =
        """
        const originalFetch = window.fetch;
        window.fetch = (input, init) => {
            const url = typeof input === 'string' ? input : input.url;
            if (!url.startsWith('https://raw.githubusercontent.com/')) {
                return originalFetch(input, init);
            }
            const png = atob('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==');
            const bytes = Uint8Array.from(png, character => character.charCodeAt(0));
            return Promise.resolve(new Response(bytes, { headers: { 'Content-Type': 'image/png' } }));
        };
        """;

    [Fact]
    public async Task AC047_images_of_planned_exercises_are_shown_without_network()
    {
        await using var context = await app.Browser.NewContextAsync();
        context.SetDefaultTimeout(5000);
        await context.AddInitScriptAsync(FakeImageHost);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await page.GotoAsync(server.Url);
        await page.EvaluateAsync("() => navigator.serviceWorker.ready.then(() => true)");
        await TrainingTests.StartTrainingAsync(page, server);
        await page.WaitForFunctionAsync(
            "async () => (await (await caches.open('exercise-images')).keys()).length === 2");

        await context.SetOfflineAsync(true);
        await page.ReloadAsync();
        await page.Locator("#exercise-1-open").ClickAsync();

        var images = page.Locator("[data-testid=exercise] img");
        await Assertions.Expect(images).ToHaveCountAsync(2);
        await Assertions.Expect(images.First).ToHaveJSPropertyAsync("naturalWidth", 1);
    }
}
