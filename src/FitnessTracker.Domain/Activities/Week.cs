using System.Globalization;

namespace FitnessTracker.Domain.Activities;

public readonly record struct Week(DateOnly Monday)
{
    public DateOnly Sunday => Monday.AddDays(6);

    public int Number => ISOWeek.GetWeekOfYear(Monday.ToDateTime(TimeOnly.MinValue));

    public IEnumerable<DateOnly> Days => Enumerable.Range(0, 7).Select(Monday.AddDays);

    public static Week Of(DateOnly date) => new(date.AddDays(-(((int)date.DayOfWeek + 6) % 7)));

    public Week AddWeeks(int weeks) => new(Monday.AddDays(7 * weeks));

    public int WeeksSince(Week earlier) => (Monday.DayNumber - earlier.Monday.DayNumber) / 7;
}
