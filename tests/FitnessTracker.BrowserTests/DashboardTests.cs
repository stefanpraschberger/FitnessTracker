using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

[Collection(PublishedAppCollection.Name)]
public class DashboardTests(PublishedApp app)
{
    private const string LongDay = "Oberkörper mit Schwerpunkt Brust und Schultern neu";

    private static readonly DateTime Sunday = new(2027, 1, 17, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task AC222_AC229_AC302_AC304_dashboard_can_be_read_and_changed_without_network()
    {
        await using var context = await app.Browser.NewContextAsync();
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await OpenAsync(context, server);
        await page.EvaluateAsync("() => navigator.serviceWorker.ready.then(() => true)");
        await context.SetOfflineAsync(true);
        await page.ReloadAsync();

        await Assertions.Expect(page.GetByText("Woche 3 von 10")).ToBeVisibleAsync();
        await Assertions.Expect(page.GetByTestId("chart-week")).ToHaveCountAsync(8);
        await page.Locator("#activity-running").ClickAsync();
        await Assertions.Expect(page.GetByTestId("day-unit")).ToHaveCountAsync(6);
        await page.GetByRole(AriaRole.Button, new() { Name = "Laufen löschen" }).ClickAsync();
        await Assertions.Expect(page.GetByTestId("day-unit")).ToHaveCountAsync(5);

        await Assertions.Expect(page.GetByTestId("done-exercise")).ToBeHiddenAsync();
        await page.Locator("#day-details summary").ClickAsync();
        await Assertions.Expect(page.GetByTestId("done-exercise")).ToContainTextAsync("1 × 10 Wdh. × 20 kg");

        await Assertions.Expect(page.GetByTestId("past-week").First).ToBeHiddenAsync();
        await page.Locator("#past > summary").ClickAsync();
        await page.GetByTestId("past-week").Nth(1).ClickAsync();
        await Assertions.Expect(page.Locator("#week .week-title")).ToBeInViewportAsync();
        await Assertions.Expect(page.Locator("#week")).ToContainTextAsync("KW 53 · 28.12.2026–03.01.");
        await page.GetByTestId("calendar-day").First.ClickAsync();
        await page.Locator("#activity-skiing").ClickAsync();
        await Assertions.Expect(page.GetByTestId("calendar-day").First).ToContainTextAsync("S");
        await StoredDocument.WaitUntilAsync(page, "data.activities.some(activity => activity.typeId === 'skiing' && activity.date === '2026-12-28')");

        await page.ReloadAsync();
        await Assertions.Expect(page.GetByTestId("past-week").Nth(1)).ToContainTextAsync("Skifahren 1");
    }

    [Fact]
    public async Task AC230_full_week_and_a_long_name_fit_into_360_pixels()
    {
        await using var context = await app.Browser.NewContextAsync(new() { ViewportSize = new() { Width = 360, Height = 740 } });
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await OpenAsync(context, server);
        await Assertions.Expect(page.GetByTestId("calendar-day").Last.Locator(".kind")).ToHaveCountAsync(4);
        await Assertions.Expect(page.GetByTestId("day").First).ToContainTextAsync(LongDay);

        await page.Locator("#past > summary").ClickAsync();
        await page.Locator("#other-days > summary").ClickAsync();
        await page.Locator("#day-details summary").ClickAsync();
        await page.Locator("#backup-reminder > summary").ClickAsync();
        await Assertions.Expect(page.Locator("#backup-reminder a")).ToBeVisibleAsync();

        Assert.Equal(50, LongDay.Length);
        Assert.Equal(360, await page.EvaluateAsync<int>("() => document.documentElement.scrollWidth"));
        var clipped = await page.EvaluateAsync<int>(
            "() => [...document.querySelectorAll('.calendar-day, .chart-week, .week-entries li')].filter(element => element.scrollWidth > element.clientWidth + 1).length");
        Assert.Equal(0, clipped);
    }

    [Fact]
    public async Task AC231_returning_to_the_app_on_the_next_day_shows_the_new_week()
    {
        await using var context = await app.Browser.NewContextAsync();
        context.SetDefaultTimeout(5000);
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await OpenAsync(context, server);
        await Assertions.Expect(page.Locator("#week")).ToContainTextAsync("KW 2");

        await page.Clock.SetFixedTimeAsync(Sunday.AddDays(1));
        await page.EvaluateAsync("() => document.dispatchEvent(new Event('visibilitychange'))");

        await Assertions.Expect(page.Locator("#week")).ToContainTextAsync("KW 3 · 18.01.–24.01.");
        await Assertions.Expect(page.Locator("#day-details")).ToContainTextAsync("Montag, 18.01.");
    }

    private static async Task<IPage> OpenAsync(IBrowserContext context, StaticFileServer server)
    {
        var page = await context.NewPageAsync();
        await page.Clock.SetFixedTimeAsync(Sunday);
        await page.GotoAsync(server.Url);
        await Assertions.Expect(page.GetByText("Noch kein Plan")).ToBeVisibleAsync();
        await StoredDocument.ReplaceAsync(page, Document());
        await page.ReloadAsync();
        await Assertions.Expect(page.Locator("#plan-card")).ToBeVisibleAsync();
        return page;
    }

    private static string Document()
    {
        string[] types = ["hiit", "mobility", "mobility", "own"];
        var week = Enumerable.Range(11, 7).SelectMany(day => types.Select((type, index) => Activity($"{day}-{index}", type, $"2027-01-{day}")));
        string[] earlier =
        [
            Activity("a", "running", "2027-01-05"),
            Activity("b", "mtb", "2026-12-15"),
            Activity("c", "skiing", "2026-12-16"),
            Activity("d", "hiit", "2026-12-08"),
        ];
        var trainings = Enumerable.Range(11, 7).Select(day => Training($"2027-01-{day}")).Append(Training("2027-01-04")).Append(Training("2026-12-09"));
        return
            $$"""
            {
              "ownActivityTypes": [{ "id": "own", "name": "Schwimmen" }],
              "trainingDays": { "days": [{ "id": "long", "name": "{{LongDay}}", "exercises": [] }, { "id": "push", "name": "Pushday", "exercises": [] }] },
              "trainingPlans": { "plans": [{ "id": "winter", "name": "Winter", "start": "2027-01-01", "end": "2027-03-01",
                "goals": { "gym": 3, "hiit": 1, "mobility": 3 }, "dayIds": ["push", "long"] }] },
              "finishedTrainings": [{{string.Join(",", trainings)}}],
              "activities": [{{string.Join(",", week.Concat(earlier))}}]
            }
            """;
    }

    private static string Activity(string id, string type, string date) =>
        $$"""{ "id": "{{id}}", "typeId": "{{type}}", "date": "{{date}}" }""";

    private static string Training(string date) =>
        $$"""
        { "id": "t{{date}}", "planId": "winter", "dayId": "push", "dayName": "Pushday", "date": "{{date}}", "exercises": [
          { "exerciseId": "Plank", "name": "Plank", "countingMode": "Repetitions", "sets": [{ "amount": 10, "weight": 20 }], "isDone": true }] }
        """;
}
