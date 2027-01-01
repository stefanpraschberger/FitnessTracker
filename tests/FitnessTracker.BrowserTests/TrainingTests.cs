using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

[Collection(PublishedAppCollection.Name)]
public class TrainingTests(PublishedApp app)
{
    [Fact]
    public async Task AC017_AC029_started_training_can_be_continued_after_reload()
    {
        await using var context = await app.Browser.NewContextAsync();
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await StartTrainingAsync(page, server);
        await Assertions.Expect(page.GetByTestId("exercise")).ToContainTextAsync("Plank: 3 × 10 Wdh.");

        await page.GotoAsync(server.Url);
        await page.GetByRole(AriaRole.Link, new() { Name = "Training fortsetzen" }).ClickAsync();

        await Assertions.Expect(page.GetByTestId("exercise")).ToContainTextAsync("Plank: 3 × 10 Wdh.");
    }

    [Fact]
    public async Task AC012_AC013_AC039_worksheet_values_survive_reload_with_german_decimals()
    {
        await using var context = await app.Browser.NewContextAsync(new() { Locale = "en-US" });
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await StartTrainingAsync(page, server);
        var weight = page.Locator("#exercise-1-weight-1");

        await weight.FillAsync("22,5");
        await page.Locator("#exercise-1-add-set").ClickAsync();
        await weight.FillAsync("abc");
        await weight.BlurAsync();
        await Assertions.Expect(page.GetByRole(AriaRole.Alert)).ToBeVisibleAsync();
        await Assertions.Expect(weight).ToHaveValueAsync("22,5");
        await page.Locator("#exercise-1-done").ClickAsync();
        await Assertions.Expect(page.Locator("#exercise-1-done")).ToHaveAttributeAsync("aria-pressed", "true");

        await page.ReloadAsync();

        await Assertions.Expect(page.GetByTestId("exercise")).ToContainTextAsync("Plank: 10 Wdh. × 22,5 / – / – / – kg");
        await Assertions.Expect(page.Locator("#exercise-1-done")).ToHaveAttributeAsync("aria-pressed", "true");
    }

    internal static async Task StartTrainingAsync(IPage page, StaticFileServer server)
    {
        await page.Clock.SetFixedTimeAsync(new DateTime(2027, 1, 15, 10, 0, 0, DateTimeKind.Utc));

        await page.GotoAsync(server.Url);
        await page.GetByRole(AriaRole.Link, new() { Name = "Plan anlegen" }).ClickAsync();
        await page.GetByLabel("Name des Plans").FillAsync("Winter");
        await page.GetByLabel("Beginn").FillAsync("2027-01-01");
        await page.GetByLabel("Ende").FillAsync("2027-03-01");
        await page.GetByLabel("Trainingstag 1", new() { Exact = true }).FillAsync("Push-Day");
        await page.Locator("#day-1-add").ClickAsync();
        await page.Locator("#day-1-search").FillAsync("plank");
        await page.GetByTestId("pick").GetByText("Plank", new() { Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Button, new() { Name = "Speichern" }).ClickAsync();
        await page.GetByRole(AriaRole.Link, new() { Name = "Start", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Button, new() { Name = "Push-Day" }).ClickAsync();
    }
}
