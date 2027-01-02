using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

[Collection(PublishedAppCollection.Name)]
public class DarkColorsTests(PublishedApp app)
{
    private const string UsedVariants =
        """
        () => {
            const messages = ['text-secondary', 'text-danger', 'text-success', 'validation-message', 'loading-progress-text',
                'alert alert-primary', 'alert alert-secondary', 'alert alert-info', 'alert alert-warning', 'alert alert-danger'];
            const buttons = ['btn-primary', 'btn-success', 'btn-danger', 'btn-link', 'btn-outline-primary',
                'btn-outline-secondary', 'btn-outline-danger', 'btn-outline-success'];
            const samples = messages.map(name => `<div class="${name}">${name} <a href="">Link</a></div>`)
                .concat(buttons.map(name => `<button type="button" class="btn ${name}">${name}</button>`))
                .join('');
            document.querySelector('main').insertAdjacentHTML('beforeend',
                `<div>${samples}</div><ul class="list-group"><li class="list-group-item">${samples}</li></ul><div class="card">${samples}</div>`);
            document.querySelector('#blazor-error-ui').style.display = 'block';
        }
        """;

    private const string FindProblems =
        """
        () => {
            const parse = text => {
                const [red, green, blue, alpha = 1] = text.match(/[\d.]+/g).map(Number);
                return [red, green, blue, alpha];
            };
            const blend = (front, back) => [0, 1, 2].map(index => front[index] * front[3] + back[index] * (1 - front[3])).concat(1);
            const luminance = color => {
                const [red, green, blue] = color.slice(0, 3).map(value => value / 255)
                    .map(value => value <= 0.04045 ? value / 12.92 : ((value + 0.055) / 1.055) ** 2.4);
                return 0.2126 * red + 0.7152 * green + 0.0722 * blue;
            };
            const contrast = (first, second) => {
                const [dark, light] = [luminance(first), luminance(second)].sort((left, right) => left - right);
                return (light + 0.05) / (dark + 0.05);
            };
            const backgrounds = element => {
                const below = element.parentElement ? backgrounds(element.parentElement) : [[255, 255, 255, 1]];
                const style = getComputedStyle(element);
                const layers = style.backgroundImage.includes('gradient')
                    ? style.backgroundImage.match(/rgba?\([^)]*\)/g).map(parse)
                    : [parse(style.backgroundColor)];
                return below.flatMap(back => layers.map(layer => blend(layer, back)));
            };
            const name = element => `${element.tagName.toLowerCase()}${element.id ? '#' + element.id : ''}.${[...element.classList].join('.')}`;
            const visible = [...document.querySelectorAll('body, body *')].filter(element =>
                element.checkVisibility({ visibilityProperty: true }) && element.getClientRects().length > 0);
            const problems = new Set();
            const check = (element, color, text) => {
                const ratio = Math.min(...backgrounds(element).map(back => contrast(blend(color, back), back)));
                if (ratio < 4.495) {
                    problems.add(`Kontrast ${ratio.toFixed(2)}: ${name(element)} "${text.trim().slice(0, 30)}"`);
                }
            };
            for (const element of visible.filter(element => !element.closest(':disabled, script, style, svg'))) {
                const text = element.matches('input, select, textarea')
                    ? element.value
                    : [...element.childNodes].filter(node => node.nodeType === Node.TEXT_NODE).map(node => node.data).join('');
                if (text.trim() && !element.matches('[type=checkbox], [type=radio], [type=file]')) {
                    check(element, parse(getComputedStyle(element).color), text);
                }
                if (element.placeholder && !element.value) {
                    const placeholder = getComputedStyle(element, '::placeholder');
                    const color = parse(placeholder.color);
                    color[3] *= Number(placeholder.opacity);
                    check(element, color, element.placeholder);
                }
            }
            const allowedBright = '.btn, .btn-close, .kind, .chart-segment, .progress-bar, .form-check-input, .calendar-date strong, .sidebar *, img';
            for (const element of visible.filter(element => !element.matches(allowedBright))) {
                if (parse(getComputedStyle(element).backgroundColor)[3] > 0 && backgrounds(element).some(back => luminance(back) > 0.1)) {
                    problems.add(`Helle Fläche: ${name(element)} ${getComputedStyle(element).backgroundColor}`);
                }
            }
            return [...problems];
        }
        """;

    [Theory]
    [InlineData("", "#plan-card", false)]
    [InlineData("", "[data-testid=running]", true)]
    [InlineData("plaene", "[data-testid=plan]", false)]
    [InlineData("plaene/winter", "#plan-name", false, "#plan-name=", "main button[type=submit]")]
    [InlineData("plaene/winter/kopieren", "#copy-name", false)]
    [InlineData("plaene/winter/verlaengern", "#extend-end", false)]
    [InlineData("plaene/fehlt", "[role=alert]", false)]
    [InlineData("trainingstage", "[data-testid=training-day]", false)]
    [InlineData("trainingstage/neu", "#day-name", false)]
    [InlineData("trainingstage/push", "#start", false, "#show-units")]
    [InlineData("trainingstage/push", "[data-testid=start-blocked]", true)]
    [InlineData("trainingstage/push/bearbeiten", "[data-testid=planned]", false, "[data-testid=planned]", "#add")]
    [InlineData("trainingstage/push/kopieren", "#day-name", false)]
    [InlineData("uebungen", "[data-testid=exercise]", false)]
    [InlineData("uebungen/Plank", "[data-testid=unit]", false, "#edit-exercise")]
    [InlineData("trainings", "[data-testid=training]", false)]
    [InlineData("trainings/t1", "#exercise-1-done", false, "#exercise-1-open")]
    [InlineData("nachtragen", "#backfill-date", false)]
    [InlineData("training", "#exercise-1-done", true, "#exercise-1-open", "#exercise-1-weight-1=abc", "#add-exercise", "#discard")]
    [InlineData("aktivitaeten", "#entry-date", false, "#type-form button[type=submit]")]
    [InlineData("sicherung", "#export", false)]
    [InlineData("not-found", "main p", false)]
    public async Task AC409_AC410_page_is_readable_and_dark(string path, string ready, bool isRunning, params string[] actions)
    {
        await using var context = await NewContextAsync();
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await OpenAsync(context, server, path, ready, isRunning);
        await UseSchemeAsync(page, "dark");
        foreach (var action in actions)
        {
            var parts = action.Split('=', 2);
            if (action.StartsWith('#') && parts.Length == 2 && !action.Contains('['))
            {
                await page.Locator(parts[0]).FillAsync(parts[1]);
                await page.Locator(parts[0]).BlurAsync();
            }
            else
            {
                await page.Locator(action).First.ClickAsync();
            }
        }

        await page.EvaluateAsync("() => document.querySelectorAll('details').forEach(element => element.open = true)");

        Assert.Empty(await page.EvaluateAsync<string[]>(FindProblems));
    }

    [Fact]
    public async Task AC409_AC410_all_messages_and_buttons_are_readable_and_dark()
    {
        await using var context = await NewContextAsync();
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await OpenAsync(context, server, "not-found", "main p", isRunning: false);
        await UseSchemeAsync(page, "dark");

        await page.EvaluateAsync(UsedVariants);

        Assert.Empty(await page.EvaluateAsync<string[]>(FindProblems));
    }

    [Fact]
    public async Task AC411_light_colors_stay_the_same()
    {
        await using var context = await NewContextAsync();
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await OpenAsync(context, server, "", "#plan-card", isRunning: false);
        await UseSchemeAsync(page, "light");

        await ExpectColorAsync(page, "body", "background-color", "rgb(255, 255, 255)");
        await ExpectColorAsync(page, "body", "color", "rgb(33, 37, 41)");
        await ExpectColorAsync(page, "#plan-card", "background-color", "rgb(255, 255, 255)");
        await ExpectColorAsync(page, "#plan-card .next-day a", "color", "rgb(0, 113, 193)");
        await ExpectColorAsync(page, "#backup-reminder > summary", "background-color", "rgb(255, 246, 220)");
        await ExpectColorAsync(page, ".kind-0", "background-color", "rgb(37, 125, 224)");
        await ExpectColorAsync(page, ".kind-0", "color", "rgb(255, 255, 255)");
        await ExpectColorAsync(page, "#activity-hiit", "color", "rgb(13, 110, 253)");
        await ExpectColorAsync(page, "#blazor-error-ui", "background-color", "rgb(255, 255, 224)");

        await page.GotoAsync($"{server.Url}trainingstage/push");
        await ExpectColorAsync(page, ".exercise-hint", "background-color", "rgb(255, 246, 220)");
        await ExpectColorAsync(page, "[data-testid=exercise]", "background-color", "rgb(255, 255, 255)");
    }

    [Theory]
    [InlineData("light")]
    [InlineData("dark")]
    public async Task AC412_exercise_images_are_not_altered(string scheme)
    {
        await using var context = await NewContextAsync();
        await using var server = await StaticFileServer.StartAsync(app.WebRootPath);
        var page = await OpenAsync(context, server, "uebungen/Plank", "[data-testid=unit]", isRunning: false);
        await UseSchemeAsync(page, scheme);

        var images = await page.EvaluateAsync<string[]>(
            "() => [...document.querySelectorAll('main img')].map(image => getComputedStyle(image)).map(style => `${style.filter} ${style.opacity} ${style.mixBlendMode}`)");

        Assert.Equal(["none 1 normal", "none 1 normal"], images);
    }

    private static Task ExpectColorAsync(IPage page, string selector, string property, string color) =>
        Assertions.Expect(page.Locator(selector).First).ToHaveCSSAsync(property, color);

    private static Task UseSchemeAsync(IPage page, string scheme) =>
        page.EvaluateAsync("scheme => document.documentElement.setAttribute('data-bs-theme', scheme)", scheme);

    private async Task<IBrowserContext> NewContextAsync()
    {
        var context = await app.Browser.NewContextAsync(new() { ReducedMotion = ReducedMotion.Reduce });
        context.SetDefaultTimeout(5000);
        return context;
    }

    private static async Task<IPage> OpenAsync(
        IBrowserContext context, StaticFileServer server, string path, string ready, bool isRunning)
    {
        var page = await context.NewPageAsync();
        await page.Clock.SetFixedTimeAsync(new DateTime(2027, 1, 15, 10, 0, 0, DateTimeKind.Utc));
        await page.GotoAsync(server.Url);
        await Assertions.Expect(page.GetByText("Noch kein Plan")).ToBeVisibleAsync();
        await StoredDocument.ReplaceAsync(page, Document(isRunning));
        await page.GotoAsync($"{server.Url}{path}");
        await Assertions.Expect(page.Locator(ready).First).ToBeVisibleAsync();
        return page;
    }

    private static string Document(bool isRunning) =>
        $$"""
        {
          "ownExercises": { "exercises": [{ "id": "own", "name": "Wandsitz", "countingMode": "Seconds" }] },
          "ownActivityTypes": [{ "id": "swim", "name": "Schwimmen" }],
          "trainingDays": { "days": [
            { "id": "push", "name": "Pushday", "exercises": [
              { "main": { "exerciseId": "Plank", "sets": 3, "amount": 10, "maxAmount": 12 }, "substitute": { "exerciseId": "own", "sets": 2, "amount": 30 } },
              { "main": { "exerciseId": "own", "sets": 2, "amount": 30 } }] },
            { "id": "pull", "name": "Pullday", "exercises": [] }] },
          "trainingPlans": { "plans": [{ "id": "winter", "name": "Winter", "start": "2027-01-01", "end": "2027-03-01",
            "goals": { "gym": 3, "hiit": 1, "mobility": 3 }, "dayIds": ["push", "pull"] }] },
          "finishedTrainings": [{{Training("t0", "2027-01-05")}}, {{Training("t1", "2027-01-15")}}],
          "activities": [
            { "id": "a", "typeId": "hiit", "date": "2027-01-15" }, { "id": "b", "typeId": "mobility", "date": "2027-01-15" },
            { "id": "c", "typeId": "mtb", "date": "2027-01-15" }, { "id": "d", "typeId": "running", "date": "2027-01-15" },
            { "id": "e", "typeId": "skiing", "date": "2027-01-15" }, { "id": "f", "typeId": "swim", "date": "2027-01-15" }],
          "showsUpdateNotice": true,
          "runningTraining": {{(isRunning ? RunningTraining : "null")}}
        }
        """;

    private const string RunningTraining =
        """
        { "planId": "winter", "dayId": "push", "dayName": "Pushday", "date": "2027-01-15", "exercises": [
          { "exerciseId": "Plank", "name": "Plank", "countingMode": "Repetitions", "target": { "min": 10, "max": 12 },
            "sets": [{ "amount": 10, "weight": 20 }, { "amount": 10, "weight": null }],
            "alternative": { "exerciseId": "own", "name": "Wandsitz", "countingMode": "Seconds", "sets": [{ "amount": 30 }], "isSubstitute": true } },
          { "exerciseId": "Pushups", "name": "Pushups", "countingMode": "Repetitions", "sets": [{ "amount": 10 }], "isDone": true, "note": "gut" }] }
        """;

    private static string Training(string id, string date) =>
        $$"""
        { "id": "{{id}}", "planId": "winter", "dayId": "push", "dayName": "Pushday", "date": "{{date}}", "exercises": [
          { "exerciseId": "Plank", "name": "Plank", "countingMode": "Repetitions", "sets": [{ "amount": 10, "weight": 20 }], "isDone": true, "note": "mehr Gewicht" }] }
        """;
}
