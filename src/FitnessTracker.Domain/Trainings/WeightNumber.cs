using System.Globalization;

namespace FitnessTracker.Domain.Trainings;

public static class WeightNumber
{
    public static bool TryParse(string? text, out decimal? weight)
    {
        weight = null;
        if (string.IsNullOrWhiteSpace(text))
        {
            return true;
        }

        if (!decimal.TryParse(
            text.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value))
        {
            return false;
        }

        weight = value;
        return true;
    }
}
