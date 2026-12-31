using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

[Collection(PublishedAppCollection.Name)]
public class PlanStorageTests(PublishedApp app)
{
    [Theory]
    [InlineData("de-AT")]
    [InlineData("en-US")]
    [InlineData("ja-JP")]
    public async Task AC001_saved_plan_survives_reload_and_shows_german_dates(string browserLanguage)
    {
        await using var context = await app.Browser.NewContextAsync(new() { Locale = browserLanguage });
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();

        await page.GotoAsync(server.Url);
        await page.GetByRole(AriaRole.Link, new() { Name = "Pläne", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Link, new() { Name = "Plan anlegen" }).ClickAsync();
        await page.GetByLabel("Name des Plans").FillAsync("Winter");
        await page.GetByLabel("Beginn").FillAsync("2027-01-01");
        await page.GetByLabel("Ende").FillAsync("2027-03-01");
        await page.GetByLabel("Trainingstag 1", new() { Exact = true }).FillAsync("Push-Day");
        await page.GetByRole(AriaRole.Button, new() { Name = "Speichern" }).ClickAsync();
        await Assertions.Expect(page.GetByTestId("plan")).ToContainTextAsync("01.01.2027 – 01.03.2027");

        await page.ReloadAsync();
        await page.GetByRole(AriaRole.Link, new() { Name = "Winter" }).ClickAsync();

        await Assertions.Expect(page.GetByLabel("Beginn")).ToHaveValueAsync("2027-01-01");
        await Assertions.Expect(page.GetByLabel("Trainingstag 1", new() { Exact = true })).ToHaveValueAsync("Push-Day");
    }
}
