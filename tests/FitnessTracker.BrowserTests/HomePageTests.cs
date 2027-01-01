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
        await TrainingTests.CreateDayAsync(page, "Push-Day");
        await TrainingTests.CreatePlanAsync(page, "Push-Day");
        await page.GetByRole(AriaRole.Link, new() { Name = "Start", Exact = true }).ClickAsync();
        await Assertions.Expect(page.GetByText("Plan beginnt am 01.01.2027")).ToBeVisibleAsync();

        await page.Clock.SetFixedTimeAsync(new DateTime(2026, 12, 31, 23, 30, 0, DateTimeKind.Utc));
        await page.ReloadAsync();

        await Assertions.Expect(page.GetByTestId("day")).ToContainTextAsync("Push-Day");
    }
}
