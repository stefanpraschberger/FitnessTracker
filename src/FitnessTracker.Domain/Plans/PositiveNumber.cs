using System.Globalization;

namespace FitnessTracker.Domain.Plans;

public static class PositiveNumber
{
    public static bool TryParse(string? text, out int value) =>
        int.TryParse(text?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out value) && value >= 1;
}
