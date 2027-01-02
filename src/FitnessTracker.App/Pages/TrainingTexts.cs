using System.Globalization;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Trainings;

namespace FitnessTracker.App.Pages;

public static class TrainingTexts
{
    private static readonly CultureInfo _german = CultureInfo.GetCultureInfo("de-DE");

    public static string SetsText(this TrainingExercise exercise) =>
        SetsText(exercise.Sets, exercise.CountingMode == CountingMode.Seconds ? "Sek." : "Wdh.");

    public static string CompactSetsText(this TrainingExercise exercise)
    {
        var amounts = exercise.Sets.Select(set => set.Amount).Distinct().Count() == 1
            ? $"{exercise.Sets.Count} × {exercise.Sets[0].Amount}"
            : string.Join("/", exercise.Sets.Select(set => set.Amount));
        var text = $"{amounts} {exercise.CountingMode.UnitText()}";
        var weights = exercise.Sets.Select(set => set.Weight).ToArray();
        return weights.All(weight => weight is null)
            ? text
            : $"{text} × {string.Join("/", (weights.Distinct().Count() == 1 ? weights[..1] : weights).Select(WeightText))} kg";
    }

    public static string TotalText(this TrainingExercise exercise) =>
        exercise.TotalWeight is { } total ? $"Gesamt {total.ToString("#,0.###", _german)} kg" : "Gesamt –";

    public static string WeightText(this decimal? weight) => weight?.ToString("0.###", _german) ?? "–";

    private static string SetsText(IReadOnlyList<TrainingSet> sets, string unit)
    {
        var isUniform = sets.Select(set => set.Amount).Distinct().Count() == 1;
        var amounts = isUniform ? $"{sets[0].Amount}" : string.Join(" / ", sets.Select(set => set.Amount));
        if (sets.All(set => set.Weight is null))
        {
            return isUniform ? $"{sets.Count} × {amounts} {unit}" : $"{amounts} {unit}";
        }

        return $"{amounts} {unit} × {string.Join(" / ", sets.Select(set => set.Weight.WeightText()))} kg";
    }
}
