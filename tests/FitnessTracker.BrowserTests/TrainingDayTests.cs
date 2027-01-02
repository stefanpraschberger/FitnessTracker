using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

[Collection(PublishedAppCollection.Name)]
public class TrainingDayTests(PublishedApp app)
{
    private const string LongDay = "Oberkörper mit Schwerpunkt Brust, Schultern und Trizeps";
    private const string LongNote = "nächstes Mal 2,5 kg mehr, Ellbogen enger führen und Schulterblätter zusammenziehen";

    private const string OldDocument =
        """
        {
          "ownExercises": { "exercises": [{ "id": "own", "name": "Wandsitz", "countingMode": "Seconds" }] },
          "trainingPlans": { "plans": [{ "id": "old", "name": "Alter Plan", "start": "2027-01-01", "end": "2027-03-01",
            "goals": { "gym": 3, "hiit": 1, "mobility": 1 }, "days": [{ "id": "a", "name": "Push-Day", "exercises": [] }] }] },
          "lastBackup": "2027-01-14"
        }
        """;

    [Fact]
    public async Task AC131_training_day_hint_and_history_are_readable_without_network()
    {
        await using var context = await app.Browser.NewContextAsync();
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await TrainingTests.StartTrainingAsync(page, server);
        await FinishWithNoteAsync(page, "mehr Gewicht");
        await page.EvaluateAsync("() => navigator.serviceWorker.ready.then(() => true)");

        await context.SetOfflineAsync(true);
        await page.ReloadAsync();
        await page.GetByTestId("day").GetByRole(AriaRole.Link).ClickAsync();

        await Assertions.Expect(page.GetByTestId("hint")).ToHaveTextAsync("Hinweis 15.01.: mehr Gewicht");
        await Assertions.Expect(page.GetByTestId("unit")).ToHaveCountAsync(0);
        await page.Locator("#show-units").CheckAsync();
        await Assertions.Expect(page.GetByTestId("unit")).ToContainTextAsync("10 Wdh. × 22,5 / – / – kg");
        await page.GetByRole(AriaRole.Link, new() { Name = "Plank", Exact = true }).ClickAsync();
        await Assertions.Expect(page.GetByTestId("unit")).ToContainTextAsync("Gesamt 225 kg");
    }

    [Fact]
    public async Task AC128_AC136_old_plans_are_removed_once_and_the_notice_stays_until_it_is_closed()
    {
        await using var context = await app.Browser.NewContextAsync();
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await page.Clock.SetFixedTimeAsync(new DateTime(2027, 1, 15, 10, 0, 0, DateTimeKind.Utc));
        await page.GotoAsync(server.Url);
        await Assertions.Expect(page.GetByText("Noch kein Plan")).ToBeVisibleAsync();
        await Assertions.Expect(page.Locator("#update-notice")).ToHaveCountAsync(0);
        await StoredDocument.ReplaceAsync(page, OldDocument);

        await page.ReloadAsync();
        await Assertions.Expect(page.Locator("#update-notice")).ToBeVisibleAsync();
        await Assertions.Expect(page.GetByText("Noch kein Plan")).ToBeVisibleAsync();
        await page.ReloadAsync();
        await page.Locator("#update-notice-close").ClickAsync();
        await Assertions.Expect(page.Locator("#update-notice")).ToHaveCountAsync(0);
        await TrainingTests.CreateDayAsync(page, "Push-Day");
        await page.GotoAsync(server.Url);
        await page.GetByRole(AriaRole.Link, new() { Name = "Trainingstage", Exact = true }).ClickAsync();
        await Assertions.Expect(page.GetByTestId("training-day")).ToHaveCountAsync(1);
        await page.GetByRole(AriaRole.Link, new() { Name = "Übungen", Exact = true }).ClickAsync();

        await Assertions.Expect(page.GetByTestId("exercise").Filter(new() { HasText = "Wandsitz" })).ToBeVisibleAsync();
    }

    [Fact]
    public async Task AC132_AC314_AC318_all_pages_fit_into_360_pixels_without_horizontal_scrolling()
    {
        await using var context = await app.Browser.NewContextAsync();
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await context.NewPageAsync();
        await page.Clock.SetFixedTimeAsync(new DateTime(2027, 1, 15, 10, 0, 0, DateTimeKind.Utc));
        await page.GotoAsync(server.Url);
        await page.EvaluateAsync("() => navigator.serviceWorker.ready.then(() => true)");
        await TrainingTests.CreateDayAsync(page, LongDay, "Plank", "Barbell Bench Press - Medium Grip");
        var day = page.Url[server.Url.Length..];
        await TrainingTests.CreatePlanAsync(page, LongDay);
        var plan = await page.GetByTestId("plan").GetByRole(AriaRole.Link).First.GetAttributeAsync("href");
        await TrainingTests.StartDayAsync(page, LongDay);
        await FinishWithNoteAsync(page, LongNote);
        await page.SetViewportSizeAsync(360, 740);

        await ExpectFitsAsync(page, server, "", "[data-testid=day]");
        await ExpectFitsAsync(page, server, "trainingstage", "[data-testid=training-day]");
        await ExpectFitsAsync(page, server, day, "[data-testid=hint]");
        await page.Locator("#show-units").CheckAsync();
        await ExpectNoHorizontalScrollingAsync(page, "units");
        await ExpectFitsAsync(page, server, $"{day}/bearbeiten", "[data-testid=planned]");
        await page.GetByTestId("planned").First.ClickAsync();
        await page.Locator("#exercise-1-max-amount").FillAsync("12");
        await ExpectNoHorizontalScrollingAsync(page, "range");
        await page.GetByRole(AriaRole.Button, new() { Name = "Speichern" }).ClickAsync();
        await Assertions.Expect(page.GetByText("3 × 10–12 Wdh.")).ToBeVisibleAsync();
        await ExpectFitsAsync(page, server, plan!, "[data-testid=assigned-day]");
        await ExpectFitsAsync(page, server, "uebungen/Plank", "[data-testid=unit]");
        await page.GotoAsync($"{server.Url}{day}");
        await page.Locator("#start").ClickAsync();
        await page.Locator("#exercise-1-open").ClickAsync();
        await Assertions.Expect(page.GetByTestId("unit")).ToBeHiddenAsync();
        await page.Locator("#exercise-1-units summary").ClickAsync();
        await Assertions.Expect(page.GetByTestId("unit")).ToBeVisibleAsync();
        await Assertions.Expect(page.GetByTestId("target")).ToHaveTextAsync("Soll: 10–12 Wdh.");
        await page.Locator("#exercise-1-amount-1").FillAsync("100");
        await page.Locator("#exercise-1-weight-1").FillAsync("122,5");
        await ExpectNoHorizontalScrollingAsync(page, "training");
        var clipped = await page.EvaluateAsync<string[]>(
            "() => [...document.querySelectorAll('.set-grid input')].filter(element => element.scrollWidth > element.clientWidth + 1).map(element => `${element.id}: ${element.scrollWidth} > ${element.clientWidth}`)");
        Assert.Empty(clipped);
        await page.Locator("#exercise-1-clear-hint").ClickAsync();
        await StoredDocument.WaitUntilAsync(page, "data.clearedHints?.length > 0");
        await page.ReloadAsync();
        await Assertions.Expect(page.Locator("#exercise-1-done")).ToBeVisibleAsync();
        await Assertions.Expect(page.GetByTestId("hint")).ToHaveCountAsync(0);
    }

    private static async Task FinishWithNoteAsync(IPage page, string note)
    {
        await page.Locator("#exercise-1-weight-1").FillAsync("22,5");
        await page.Locator("#exercise-1-weight-1").BlurAsync();
        await page.Locator("#exercise-1-open").ClickAsync();
        await page.Locator("#exercise-1-note").FillAsync(note);
        await page.Locator("#exercise-1-note").BlurAsync();
        await page.Locator("#exercise-1-done").ClickAsync();
        await page.Locator("#finish").ClickAsync();
        await Assertions.Expect(page.GetByTestId("day")).ToHaveCountAsync(1);
    }

    private static async Task ExpectFitsAsync(IPage page, StaticFileServer server, string path, string content)
    {
        await page.GotoAsync($"{server.Url}{path}");
        await Assertions.Expect(page.Locator(content).First).ToBeVisibleAsync();
        await ExpectNoHorizontalScrollingAsync(page, path);
    }

    private static async Task ExpectNoHorizontalScrollingAsync(IPage page, string path)
    {
        var width = await page.EvaluateAsync<int>("() => document.documentElement.scrollWidth");

        Assert.True(width <= 360, $"{path} is {width} pixels wide");
    }
}
