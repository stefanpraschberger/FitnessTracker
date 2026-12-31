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

    [Fact]
    public async Task AC001_AC037_AC039_planned_exercises_survive_reload_and_keep_valid_values()
    {
        await using var context = await app.Browser.NewContextAsync();
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();

        await page.GotoAsync(server.Url);
        await page.GetByRole(AriaRole.Link, new() { Name = "Übungen", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Link, new() { Name = "Plank", Exact = true }).ClickAsync();
        await page.GetByLabel("Zählweise").SelectOptionAsync("Sekunden");
        await page.GetByRole(AriaRole.Button, new() { Name = "Speichern" }).ClickAsync();
        await Assertions.Expect(page.GetByRole(AriaRole.Status)).ToHaveTextAsync("Gespeichert.");

        await page.GetByRole(AriaRole.Link, new() { Name = "Pläne", Exact = true }).ClickAsync();
        await page.GetByRole(AriaRole.Link, new() { Name = "Plan anlegen" }).ClickAsync();
        await page.GetByLabel("Name des Plans").FillAsync("Winter");
        await page.GetByLabel("Beginn").FillAsync("2027-01-01");
        await page.GetByLabel("Ende").FillAsync("2027-03-01");
        await page.GetByLabel("Trainingstag 1", new() { Exact = true }).FillAsync("Push-Day");
        await page.Locator("#day-1-add").ClickAsync();
        await page.Locator("#day-1-search").FillAsync("plank");
        await page.GetByTestId("pick").GetByText("Plank", new() { Exact = true }).ClickAsync();
        await page.Locator("#day-1-exercise-1-amount").FillAsync("45");
        await page.Locator("#day-1-exercise-1-sets").FillAsync("0");
        await page.Locator("#day-1-exercise-1-sets").BlurAsync();
        await Assertions.Expect(page.GetByRole(AriaRole.Alert)).ToHaveTextAsync("Bitte gib eine ganze Zahl ab 1 ein.");
        await Assertions.Expect(page.Locator("#day-1-exercise-1-sets")).ToHaveValueAsync("3");
        await page.GetByRole(AriaRole.Button, new() { Name = "Speichern" }).ClickAsync();
        await Assertions.Expect(page.GetByTestId("plan")).ToHaveCountAsync(1);

        await page.ReloadAsync();
        await page.GetByRole(AriaRole.Link, new() { Name = "Winter" }).ClickAsync();

        await Assertions.Expect(page.GetByTestId("planned")).ToHaveTextAsync("Plank: 3 × 45 Sek.");
    }
}
