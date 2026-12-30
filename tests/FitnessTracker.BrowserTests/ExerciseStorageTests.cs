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
        await page.GetByLabel("Name der Übung").FillAsync("Plank");
        await page.GetByRole(AriaRole.Button, new() { Name = "Übung anlegen" }).ClickAsync();
        await Assertions.Expect(page.GetByTestId("exercise")).ToHaveTextAsync("Plank");
        await page.CloseAsync();

        var reopened = await context.NewPageAsync();
        await OpenExercisesAsync(reopened, server);

        await Assertions.Expect(reopened.GetByTestId("exercise")).ToHaveTextAsync("Plank");
    }

    private static async Task OpenExercisesAsync(IPage page, StaticFileServer server)
    {
        await page.GotoAsync(server.Url);
        await page.GetByRole(AriaRole.Link, new() { Name = "Übungen" }).ClickAsync();
    }
}
