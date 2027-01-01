using System.Globalization;
using FitnessTracker.Domain.Activities;

namespace FitnessTracker.App.Pages;

public static class WeekTexts
{
    private const int PredefinedKinds = 6;
    private const int OwnColors = 2;

    private static readonly CultureInfo _german = CultureInfo.GetCultureInfo("de-DE");

    public static string NumberText(this Week week) => $"KW {week.Number}";

    public static string Title(this Week week, DateOnly today) =>
        $"{week.NumberText()} · {week.Monday.ShortDateText(today)}–{week.Sunday.ShortDateText(today)}";

    public static string WeekdayText(this DateOnly date) => date.ToString("dddd", _german);

    public static string ShortWeekdayText(this DateOnly date) => date.ToString("ddd", _german)[..2];

    public static string ResultText(this WeekEntry entry) =>
        $"{entry.Kind.Name} {entry.Count}{(entry.Goal is null ? "" : $"/{entry.Goal}")}{(entry.IsReached ? " ✓" : "")}";

    public static string CountsText(this IEnumerable<WeekEntry> entries)
    {
        var counts = entries.Where(entry => entry.Count > 0).Select(entry => $"{entry.Kind.Name} {entry.Count}").ToArray();
        return counts.Length == 0 ? "keine Aktivität" : string.Join(", ", counts);
    }

    public static string ColorClass(this ActivityKind kind) =>
        $"kind-{(kind.Position < PredefinedKinds ? kind.Position : PredefinedKinds + ((kind.Position - PredefinedKinds) % OwnColors))}";
}
