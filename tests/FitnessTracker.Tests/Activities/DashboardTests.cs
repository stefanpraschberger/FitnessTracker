using AngleSharp.Dom;
using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Activities;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Domain.Trainings;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.Activities;

public sealed class DashboardTests : IDisposable
{
    private static readonly DateOnly Friday = new(2027, 1, 15);

    private static readonly TrainingPlan Winter = new(
        "winter", "Winter", new(2027, 1, 1), new(2027, 3, 1), WeeklyGoals.Default, ["push", "pull", "full"]);

    private static readonly TrainingDays Days = new(
    [
        new("push", "Push-Day") { Exercises = [new(new("press", 3, 10)), new(new("dips", 3, 10))] },
        new("pull", "Pull-Day") { Exercises = [new(new("row", 3, 10))] },
        new("full", "Ganzkörpertag"),
    ]);

    private static readonly AppData WithPlan = AppData.Empty with { TrainingPlans = new([Winter]), TrainingDays = Days };

    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();
    private readonly FakeAppResume _resume = new();
    private readonly FixedTimeProvider _time = new(Friday);

    public DashboardTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<IAppResume>(_resume);
        _context.Services.AddSingleton<TimeProvider>(_time);
        _context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog());
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC201_AC202_plan_card_shows_progress_next_day_and_the_others_in_plan_order()
    {
        var home = await RenderAsync(WithPlan with
        {
            FinishedTrainings =
            [
                Training("1", new(2027, 1, 4), "pull"),
                Training("2", new(2027, 1, 8), "push"),
                Training("3", new(2027, 1, 7), "pull", isDone: false),
            ],
        });

        var card = home.Find("#plan-card");
        Assert.Contains("Winter", card.TextContent);
        Assert.Contains("Woche 3 von 10", card.TextContent);
        Assert.Equal("30", card.QuerySelector("[role=progressbar]")!.GetAttribute("aria-valuenow"));
        Assert.Equal(["Pull-Day", "Push-Day", "Ganzkörpertag"], home.FindAll("[data-testid=day] .day-name").Select(Text));
        var next = home.Find("[data-testid=day][aria-current=true]");
        Assert.Contains("1 Übung · zuletzt 04.01.", Text(next));
        Assert.Equal("trainingstage/pull", next.QuerySelector("a")!.GetAttribute("href"));
    }

    [Fact]
    public async Task AC201_day_without_training_says_so()
    {
        var home = await RenderAsync(WithPlan);

        Assert.Contains("2 Übungen · noch nie trainiert", Text(home.Find("[data-testid=day][aria-current=true]")));
    }

    [Fact]
    public async Task AC301_parts_follow_the_fixed_order()
    {
        var home = await RenderAsync(WithPlan with
        {
            ShowsUpdateNotice = true,
            RunningTraining = new("winter", "push", "Push-Day", Friday, []),
            FinishedTrainings = [Training("1", new(2027, 1, 5), "pull")],
        });

        string[] parts = ["data-testid=\"running\"", "id=\"update-notice\"", "id=\"week\"", "id=\"day-details\"", "id=\"past\"", "id=\"week-chart\"", "id=\"past-weeks\"", "id=\"plan-card\"", "id=\"activity-entry\""];
        var positions = parts.Select(part => home.Markup.IndexOf(part, StringComparison.Ordinal)).ToArray();
        Assert.DoesNotContain(-1, positions);
        Assert.Equal(positions.Order(), positions);
    }

    [Fact]
    public async Task AC206_AC207_calendar_shows_the_current_week_with_short_names()
    {
        var home = await RenderAsync(AppData.Empty with
        {
            FinishedTrainings = [Training("1", Friday, "push")],
            Activities = [new("1", "mobility", Friday), new("2", "mobility", Friday), new("3", "hiit", new(2027, 1, 13))],
        });

        Assert.Contains("KW 2 · 11.01.–17.01.", home.Find("#week").TextContent);
        var days = home.FindAll("[data-testid=calendar-day]");
        Assert.Equal(["Mo 11", "Di 12", "Mi 13", "Do 14", "Fr 15", "Sa 16", "So 17"], days.Select(day => Text(day.QuerySelector(".calendar-date")!)));
        Assert.Equal(["G", "M2"], days[4].QuerySelectorAll(".kind").Select(Text));
        Assert.Equal(["H"], days[2].QuerySelectorAll(".kind").Select(Text));
        Assert.Equal("Fr 15", Text(home.Find("[data-testid=calendar-day][aria-current=date] .calendar-date")));
        Assert.Contains("kind-0", days[4].QuerySelector(".kind")!.ClassList);
    }

    [Fact]
    public async Task AC208_goals_show_short_name_count_target_and_a_check()
    {
        var home = await RenderAsync(WithPlan with { Activities = [new("1", "hiit", Friday), new("2", "skiing", Friday)] });

        Assert.Equal(
            ["G Gym 0/3", "H HIIT 1/1 ✓", "M Dehnung/Mobilität 0/3", "S Skifahren 1"],
            home.FindAll("[data-testid=week-entry]").Select(Text));
    }

    [Fact]
    public async Task AC209_AC221_AC227_empty_week_history_and_chart()
    {
        var home = await RenderAsync(AppData.Empty);

        Assert.Contains("Noch keine Aktivität", home.Find("#week").TextContent);
        Assert.Contains("Noch keine vergangene Woche", home.Find("#past-weeks").TextContent);
        Assert.Empty(home.FindAll("#week-chart"));
    }

    [Fact]
    public async Task AC210_AC211_AC303_AC307_AC232_today_is_selected_and_lists_its_units()
    {
        var home = await RenderAsync(AppData.Empty with
        {
            FinishedTrainings = [Training("t1", Friday, "push")],
            Activities = [new("1", "hiit", Friday)],
        });

        Assert.Equal("Fr 15", Text(home.Find("[data-testid=calendar-day][aria-pressed=true] .calendar-date")));
        Assert.Contains("Freitag, 15.01.", home.Find("#day-details").TextContent);
        Assert.Equal(["push-Name", "HIIT"], home.FindAll("[data-testid=day-unit] .unit-name").Select(Text));
        Assert.Equal("trainings/t1", home.Find("[data-testid=day-unit] a").GetAttribute("href"));
        Assert.Contains("Eintragen für Freitag, 15.01.", home.Find("#activity-entry").TextContent);
        Assert.Equal(5, home.FindAll("#activity-entry [data-testid=activity-type]").Count);
        Assert.Equal("aktivitaeten", home.Find("#activity-entry a[href=aktivitaeten]").GetAttribute("href"));
    }

    [Fact]
    public async Task AC302_training_of_a_day_unfolds_done_exercises_with_sets_and_weights()
    {
        var training = Training("t1", Friday, "push") with
        {
            Exercises =
            [
                new("press", "Press", CountingMode.Repetitions, [new(12, 95), new(11, 95)]) { IsDone = true, Note = "gut" },
                new("plank", "Plank", CountingMode.Seconds, [new(45, null), new(45, null)]) { IsDone = true },
                new("dips", "Dips", CountingMode.Repetitions, [new(10, 5), new(10, 7.5m)]) { IsDone = true },
                new("row", "Row", CountingMode.Repetitions, [new(10, 20)]),
            ],
        };
        var home = await RenderAsync(AppData.Empty with { FinishedTrainings = [training] });

        var details = home.Find("[data-testid=day-unit] details");
        Assert.False(details.HasAttribute("open"));
        Assert.Equal(
            ["Press 12/11 Wdh. × 95 kg gut", "Plank 2 × 45 Sek.", "Dips 2 × 10 Wdh. × 5/7,5 kg"],
            details.QuerySelectorAll("[data-testid=done-exercise]").Select(Text));
    }

    [Fact]
    public async Task AC304_AC306_past_weeks_and_other_days_start_collapsed()
    {
        var home = await RenderAsync(WithPlan);

        Assert.False(home.Find("details#past").HasAttribute("open"));
        Assert.False(home.Find("details#other-days").HasAttribute("open"));
        Assert.Equal(2, home.FindAll("#other-days [data-testid=day]").Count);
        Assert.Contains("Woche 3 von 10", home.Find("#plan-card").TextContent);
    }

    [Fact]
    public async Task AC305_missing_backup_is_an_icon_that_unfolds_the_text()
    {
        var home = await RenderAsync(WithPlan);

        var reminder = home.Find("details#backup-reminder");
        Assert.False(reminder.HasAttribute("open"));
        Assert.Equal("Sicherung fehlt", reminder.QuerySelector("summary")!.GetAttribute("aria-label"));
        Assert.Equal("sicherung", reminder.QuerySelector("a")!.GetAttribute("href"));
    }

    [Fact]
    public async Task AC211_AC212_entry_goes_to_the_chosen_day_and_updates_the_week()
    {
        var home = await RenderAsync(WithPlan);

        Day(home, "Di 12").Click();
        Assert.Contains("Keine Einträge", home.Find("#day-details").TextContent);
        home.Find("#activity-hiit").Click();

        var activity = Assert.Single(_store.Data.Activities);
        Assert.Equal(("hiit", new DateOnly(2027, 1, 12)), (activity.TypeId, activity.Date));
        Assert.Equal(["H"], Day(home, "Di 12").QuerySelectorAll(".kind").Select(Text));
        Assert.Contains("H HIIT 1/1 ✓", home.FindAll("[data-testid=week-entry]").Select(Text));
        Assert.Contains("HIIT 1", home.Find("#week-chart").TextContent);
    }

    [Fact]
    public async Task AC213_deleting_an_activity_removes_it_from_the_day()
    {
        var home = await RenderAsync(AppData.Empty with { Activities = [new("1", "hiit", Friday), new("2", "hiit", Friday)] });

        home.Find("#delete-activity-1").Click();

        Assert.Equal("2", Assert.Single(_store.Data.Activities).Id);
        Assert.Equal(["H"], Day(home, "Fr 15").QuerySelectorAll(".kind").Select(Text));
    }

    [Fact]
    public async Task AC215_future_days_cannot_be_chosen()
    {
        var home = await RenderAsync(AppData.Empty);

        Assert.True(Day(home, "Sa 16").HasAttribute("disabled"));
        Assert.False(Day(home, "Fr 15").HasAttribute("disabled"));
    }

    [Fact]
    public async Task AC216_failed_save_keeps_the_entry_visible_and_can_be_repeated()
    {
        var home = await RenderAsync(AppData.Empty);
        _store.FailsOnSave = true;

        home.Find("#activity-hiit").Click();
        Assert.Single(home.FindAll("[data-testid=day-unit]"));
        Assert.Empty(_store.Data.Activities);
        _store.FailsOnSave = false;
        home.Find("#save-retry").Click();

        Assert.Single(_store.Data.Activities);
        Assert.Empty(home.FindAll("#save-error"));
    }

    [Fact]
    public async Task AC217_AC218_AC219_past_weeks_show_counts_targets_and_empty_weeks()
    {
        var home = await RenderAsync(WithPlan with
        {
            TrainingPlans = new([Winter with { Start = new(2026, 12, 28) }]),
            FinishedTrainings = [Training("1", new(2027, 1, 4), "push"), Training("2", new(2027, 1, 5), "push"), Training("3", new(2027, 1, 6), "push")],
            Activities = [new("1", "hiit", new(2027, 1, 4)), new("2", "mobility", new(2027, 1, 4)), new("3", "hiit", new(2026, 12, 21))],
        });

        var weeks = home.FindAll("[data-testid=past-week]").Select(Text).ToArray();
        Assert.Equal("KW 1 · 04.01.–10.01. 2 von 3 Zielen Gym 3/3 ✓ · HIIT 1/1 ✓ · Dehnung/Mobilität 1/3", weeks[0]);
        Assert.Equal("KW 53 · 28.12.2026–03.01. 0 von 3 Zielen keine Aktivität", weeks[1]);
        Assert.Equal("KW 52 · 21.12.2026–27.12.2026 HIIT 1", weeks[2]);
    }

    [Fact]
    public async Task AC220_more_than_four_weeks_are_shown_on_request()
    {
        var home = await RenderAsync(AppData.Empty with { Activities = [new("1", "hiit", new(2026, 12, 7))] });
        Assert.Equal(4, home.FindAll("[data-testid=past-week]").Count);

        Assert.Equal("Alle 5 Wochen anzeigen", Text(home.Find("#show-all-weeks")));
        home.Find("#show-all-weeks").Click();

        Assert.Equal(5, home.FindAll("[data-testid=past-week]").Count);
        Assert.Empty(home.FindAll("#show-all-weeks"));
    }

    [Fact]
    public async Task AC222_AC223_past_week_opens_in_the_calendar_and_leads_back()
    {
        var home = await RenderAsync(AppData.Empty with { Activities = [new("1", "hiit", new(2027, 1, 6))] });
        Assert.Empty(home.FindAll("#current-week"));

        home.Find("[data-testid=past-week]").Click();

        Assert.Contains("KW 1 · 04.01.–10.01.", home.Find("#week").TextContent);
        Assert.Empty(home.FindAll("[data-testid=calendar-day][aria-pressed=true]"));
        Assert.Contains("Tippe auf einen Tag", home.Find("#day-details").TextContent);
        Assert.Empty(home.FindAll("[data-testid=activity-type]"));
        _context.JSInterop.VerifyFocusAsyncInvoke();

        Day(home, "So 10").Click();
        home.Find("#activity-skiing").Click();
        Assert.Equal(new DateOnly(2027, 1, 10), _store.Data.Activities[^1].Date);

        home.Find("#current-week").Click();
        Assert.Contains("KW 2", home.Find("#week").TextContent);
        Assert.Equal("Fr 15", Text(home.Find("[data-testid=calendar-day][aria-pressed=true] .calendar-date")));
    }

    [Fact]
    public async Task AC225_AC226_chart_stacks_eight_weeks_with_totals_text_and_legend()
    {
        var home = await RenderAsync(AppData.Empty with
        {
            FinishedTrainings = [Training("1", Friday, "push"), Training("2", Friday, "push")],
            Activities = [new("1", "hiit", Friday), new("2", "skiing", new(2026, 11, 23)), new("3", "mtb", new(2026, 11, 22))],
        });

        var bars = home.FindAll("[data-testid=chart-week]");
        Assert.Equal(["KW 48", "KW 49", "KW 50", "KW 51", "KW 52", "KW 53", "KW 1", "KW 2"], bars.Select(bar => Text(bar.QuerySelector(".chart-label")!)));
        Assert.Equal(["1", "0", "0", "0", "0", "0", "0", "3"], bars.Select(bar => Text(bar.QuerySelector(".chart-total")!)));
        Assert.Equal(["kind-0", "kind-1"], bars[7].QuerySelectorAll(".chart-segment").Select(segment => segment.ClassList.Single(name => name.StartsWith("kind-"))));
        Assert.Equal("KW 2 · 11.01.–17.01.: Gym 2, HIIT 1", Text(bars[7].QuerySelector(".visually-hidden")!));
        Assert.Equal("KW 1 · 04.01.–10.01.: keine Aktivität", Text(bars[6].QuerySelector(".visually-hidden")!));
        Assert.Equal(["G Gym", "H HIIT", "S Skifahren"], home.FindAll("[data-testid=chart-legend]").Select(Text));
    }

    [Fact]
    public async Task R209_own_kinds_never_share_a_color_with_the_predefined_ones()
    {
        var home = await RenderAsync(AppData.Empty with
        {
            OwnActivityTypes = [new("a", "Yoga"), new("b", "Rudern"), new("c", "Tanzen")],
            Activities = [new("1", "a", Friday), new("2", "b", Friday), new("3", "c", Friday)],
        });

        Assert.Equal(
            ["kind-6", "kind-7", "kind-6"],
            Day(home, "Fr 15").QuerySelectorAll(".kind").Select(kind => kind.ClassList.Single(name => name.StartsWith("kind-"))));
    }

    [Fact]
    public async Task AC231_returning_on_a_later_day_shows_the_new_day_and_week()
    {
        var home = await RenderAsync(AppData.Empty);
        Day(home, "Di 12").Click();

        await home.InvokeAsync(_resume.ResumeAsync);
        Assert.Equal("Di 12", Text(home.Find("[data-testid=calendar-day][aria-pressed=true] .calendar-date")));

        _time.Today = new(2027, 1, 18);
        await home.InvokeAsync(_resume.ResumeAsync);

        Assert.Contains("KW 3", home.Find("#week").TextContent);
        Assert.Equal("Mo 18", Text(home.Find("[data-testid=calendar-day][aria-pressed=true] .calendar-date")));
        home.Find("#activity-hiit").Click();
        Assert.Equal(new DateOnly(2027, 1, 18), Assert.Single(_store.Data.Activities).Date);
    }

    [Fact]
    public async Task AC231_leaving_the_page_ends_the_subscription()
    {
        await RenderAsync(AppData.Empty);
        Assert.True(_resume.IsSubscribed);

        await _context.DisposeComponentsAsync();

        Assert.False(_resume.IsSubscribed);
    }

    private static IElement Day(IRenderedComponent<Home> home, string date) =>
        home.FindAll("[data-testid=calendar-day]").Single(day => Text(day.QuerySelector(".calendar-date")!) == date);

    private static string Text(IElement element) =>
        string.Join(" ", element.TextContent.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static FinishedTraining Training(string id, DateOnly date, string dayId, bool isDone = true) => new("winter", dayId, date)
    {
        Id = id,
        DayName = $"{dayId}-Name",
        Exercises = [new("press", "Press", default, [new(10, 20)]) { IsDone = isDone }],
    };

    private async Task<IRenderedComponent<Home>> RenderAsync(AppData data)
    {
        await _store.SaveAsync(data);
        return _context.Render<Home>();
    }
}
