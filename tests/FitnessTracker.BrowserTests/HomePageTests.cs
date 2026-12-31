using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

[Collection(PublishedAppCollection.Name)]
public class HomePageTests(PublishedApp app)
{
    [Fact]
    public async Task AC010_AC032_plan_becomes_active_at_local_midnight()
    {
        await using var context = await app.Browser.NewContextAsync(new() { TimezoneId = "Europe/Vienna" });
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await page.Clock.SetFixedTimeAsync(new DateTime(2026, 12, 31, 22, 30, 0, DateTimeKind.Utc));

        await page.GotoAsync(server.Url);
        await page.GetByRole(AriaRole.Link, new() { Name = "Pläne", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Link, new() { Name = "Plan anlegen" }).ClickAsync();
        await page.GetByLabel("Name des Plans").FillAsync("Winter");
        await page.GetByLabel("Beginn").FillAsync("2027-01-01");
        await page.GetByLabel("Ende").FillAsync("2027-03-01");
        await page.GetByLabel("Trainingstag 1", new() { Exact = true }).FillAsync("Push-Day");
        await page.GetByRole(AriaRole.Button, new() { Name = "Speichern" }).ClickAsync();
        await page.GetByRole(AriaRole.Link, new() { Name = "Start", Exact = true }).ClickAsync();
        await Assertions.Expect(page.GetByText("Plan beginnt am 01.01.2027")).ToBeVisibleAsync();

        await page.Clock.SetFixedTimeAsync(new DateTime(2026, 12, 31, 23, 30, 0, DateTimeKind.Utc));
        await page.ReloadAsync();

        await Assertions.Expect(page.GetByTestId("day")).ToContainTextAsync("Push-Day");
    }
}
