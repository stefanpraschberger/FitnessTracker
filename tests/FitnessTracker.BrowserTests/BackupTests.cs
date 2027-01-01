using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

[Collection(PublishedAppCollection.Name)]
public class BackupTests(PublishedApp app)
{
    [Fact]
    public async Task AC025_AC026_export_from_one_profile_is_imported_into_an_empty_one()
    {
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var path = Path.Combine(AppContext.BaseDirectory, "backup-roundtrip.json");

        await using (var source = await app.Browser.NewContextAsync())
        {
            source.SetDefaultTimeout(5000);
            var page = await source.NewPageAsync();
            await TrainingTests.StartTrainingAsync(page, server);
            await page.GetByRole(AriaRole.Link, new() { Name = "Sicherung", Exact = true }).ClickAsync();
            var download = await page.RunAndWaitForDownloadAsync(() => page.Locator("#export").ClickAsync());
            await download.SaveAsAsync(path);
        }

        await using var target = await app.Browser.NewContextAsync();
        target.SetDefaultTimeout(5000);
        var other = await target.NewPageAsync();
        await other.Clock.SetFixedTimeAsync(new DateTime(2027, 1, 16, 10, 0, 0, DateTimeKind.Utc));
        await other.GotoAsync($"{server.Url}");
        await other.GetByRole(AriaRole.Link, new() { Name = "Sicherung", Exact = true }).ClickAsync();
        await other.GetByLabel("Sicherungsdatei").SetInputFilesAsync(path);
        await other.Locator("#import-confirm").ClickAsync();
        await Assertions.Expect(other.GetByRole(AriaRole.Status)).ToContainTextAsync("eingelesen");
        await other.GetByRole(AriaRole.Link, new() { Name = "Start", Exact = true }).ClickAsync();
        await other.GetByRole(AriaRole.Link, new() { Name = "Training fortsetzen" }).ClickAsync();

        await Assertions.Expect(other.GetByTestId("exercise")).ToContainTextAsync("Plank: 3 × 10 Wdh.");
    }
}
