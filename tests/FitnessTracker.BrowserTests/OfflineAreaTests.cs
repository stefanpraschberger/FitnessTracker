using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

[Collection(PublishedAppCollection.Name)]
public class OfflineAreaTests(PublishedApp app)
{
    [Fact]
    public async Task AC020_plans_activities_search_and_descriptions_work_without_network()
    {
        await using var context = await app.Browser.NewContextAsync();
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await page.GotoAsync(server.Url);
        await page.EvaluateAsync("() => navigator.serviceWorker.ready.then(() => true)");
        await context.SetOfflineAsync(true);
        await page.ReloadAsync();

        await page.Locator("#activity-skiing").ClickAsync();
        await Assertions.Expect(page.GetByTestId("week-entry").Filter(new() { HasText = "Skifahren" }))
            .ToContainTextAsync("Skifahren 1");
        await page.GetByRole(AriaRole.Link, new() { Name = "Pläne", Exact = true }).ClickAsync();
        await Assertions.Expect(page.GetByText("Noch kein Plan.")).ToBeVisibleAsync();
        await page.GetByRole(AriaRole.Link, new() { Name = "Übungen", Exact = true }).ClickAsync();
        await page.Locator("#exercise-search").FillAsync("plank");
        await page.GetByRole(AriaRole.Link, new() { Name = "Plank", Exact = true }).ClickAsync();

        await Assertions.Expect(page.GetByTestId("description")).ToContainTextAsync(
            new System.Text.RegularExpressions.Regex("prone position"));
    }
}
