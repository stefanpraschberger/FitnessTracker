using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

[Collection(PublishedAppCollection.Name)]
public class TrainingLifecycleTests(PublishedApp app)
{
    [Fact]
    public async Task AC016_AC018_AC020_training_survives_closing_the_page_offline_and_can_be_finished()
    {
        await using var context = await app.Browser.NewContextAsync();
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await TrainingTests.StartTrainingAsync(page, server);
        await page.EvaluateAsync("() => navigator.serviceWorker.ready.then(() => true)");
        await context.SetOfflineAsync(true);
        await page.Locator("#exercise-1-weight-1").FillAsync("17,5");
        await page.Locator("#exercise-1-weight-1").BlurAsync();
        await page.Locator("#exercise-1-done").ClickAsync();
        await Assertions.Expect(page.Locator("#exercise-1-done")).ToHaveAttributeAsync("aria-pressed", "true");
        await page.WaitForFunctionAsync(
            """
            () => new Promise(resolve => {
                const open = indexedDB.open('fitness-tracker');
                open.onsuccess = () => {
                    const read = open.result.transaction('documents').objectStore('documents').get('data');
                    read.onsuccess = () => { open.result.close(); resolve(read.result.includes('"isDone":true')); };
                };
            })
            """);
        await page.CloseAsync();

        page = await context.NewPageAsync();
        await page.Clock.SetFixedTimeAsync(new DateTime(2027, 1, 15, 11, 0, 0, DateTimeKind.Utc));
        await page.GotoAsync(server.Url);
        await page.GetByRole(AriaRole.Link, new() { Name = "Training fortsetzen" }).ClickAsync();
        await Assertions.Expect(page.Locator("#exercise-1-weight-1")).ToHaveValueAsync("17,5");
        await page.Locator("#finish").ClickAsync();

        await Assertions.Expect(page.GetByTestId("running")).ToHaveCountAsync(0);
        await page.GetByRole(AriaRole.Button, new() { Name = "Push-Day" }).ClickAsync();
        await Assertions.Expect(page.Locator("#exercise-1-weight-1")).ToHaveValueAsync("17,5");
    }
}
