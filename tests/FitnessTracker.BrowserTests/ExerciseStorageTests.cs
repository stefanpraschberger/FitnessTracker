using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

[Collection(PublishedAppCollection.Name)]
public class ExerciseStorageTests(PublishedApp app)
{
    [Fact]
    public async Task AC009_added_exercise_is_still_there_after_closing_and_reopening()
    {
        await using var context = await app.Browser.NewContextAsync();
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);

        var page = await context.NewPageAsync();
        await OpenExercisesAsync(page, server);
        await page.GetByLabel("Name der Übung").FillAsync("Wandsitz");
        await page.GetByRole(AriaRole.Button, new() { Name = "Übung anlegen" }).ClickAsync();
        await Assertions.Expect(page.GetByTestId("exercise").Filter(new() { HasText = "Wandsitz" })).ToBeVisibleAsync();
        await page.CloseAsync();

        var reopened = await context.NewPageAsync();
        await OpenExercisesAsync(reopened, server);

        await Assertions.Expect(reopened.GetByTestId("exercise").Filter(new() { HasText = "Wandsitz" })).ToBeVisibleAsync();
    }

    [Fact]
    public async Task AC007_AC008_renamed_catalog_exercise_is_found_by_both_names_without_network()
    {
        await using var context = await app.Browser.NewContextAsync();
        context.SetDefaultTimeout(5000);
        var page = await context.NewPageAsync();

        await using (var server = await StaticFileServer.StartAsync(app.WebRootPath))
        {
            await OpenExercisesAsync(page, server);
            await page.EvaluateAsync("() => navigator.serviceWorker.ready.then(() => true)");
            await page.GetByRole(AriaRole.Link, new() { Name = "Plank", Exact = true }).ClickAsync();
            await page.Locator("#edit-exercise").ClickAsync();
            await page.GetByLabel("Name der Übung").FillAsync("Unterarmstütz");
            await page.GetByRole(AriaRole.Button, new() { Name = "Speichern" }).ClickAsync();
            await Assertions.Expect(page.GetByRole(AriaRole.Status)).ToHaveTextAsync("Gespeichert.");
        }

        await page.ReloadAsync();
        await page.GetByRole(AriaRole.Link, new() { Name = "Übungen", Exact = true }).ClickAsync();
        await page.GetByLabel("Suchen").FillAsync("unterarm");
        await Assertions.Expect(page.GetByTestId("exercise")).ToHaveTextAsync("Unterarmstütz");
        await page.GetByLabel("Suchen").FillAsync("plank");

        await Assertions.Expect(page.GetByTestId("exercise")).ToHaveTextAsync(["Push Up to Side Plank", "Unterarmstütz"]);
    }

    [Fact]
    public async Task AC007_shipped_catalog_lists_all_897_exercises()
    {
        await using var context = await app.Browser.NewContextAsync();
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();

        await OpenExercisesAsync(page, server);

        await Assertions.Expect(page.GetByTestId("exercise")).ToHaveCountAsync(897);
    }

    private static async Task OpenExercisesAsync(IPage page, StaticFileServer server)
    {
        await page.GotoAsync(server.Url);
        await page.GetByRole(AriaRole.Link, new() { Name = "Übungen", Exact = true }).ClickAsync();
    }
}
