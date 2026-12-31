using System.Globalization;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;

namespace FitnessTracker.App.Pages;

public static class PlanTexts
{
    public const string DatesMissing = "Bitte gib Start- und Enddatum an.";

    public const string InvalidNumber = "Bitte gib eine ganze Zahl ab 1 ein.";

    public static string UnitText(this Exercise? exercise) =>
        exercise?.CountingMode == CountingMode.Seconds ? "Sekunden" : "Wiederholungen";

    public static string TargetText(this ExerciseLibrary library, ExerciseTarget target)
    {
        var exercise = library.Find(target.ExerciseId);
        var unit = exercise?.CountingMode == CountingMode.Seconds ? "Sek." : "Wdh.";
        return $"{exercise?.Name ?? "Unbekannte Übung"}: {target.Sets} × {target.Amount} {unit}";
    }

    public static string AlreadyPlannedText(this Exercise exercise) =>
        $"{exercise.Name} ist an diesem Trainingstag schon als Haupt- oder Ersatzübung eingetragen.";

    public static string DateText(this DateOnly date) => date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

    public static string PeriodText(this TrainingPlan plan) => $"{plan.Start.DateText()} – {plan.End.DateText()}";

    public static string? ProblemText(this TrainingPlans plans, TrainingPlan plan) => plans.Check(plan) switch
    {
        PlanProblem.NameMissing => "Bitte gib dem Plan einen Namen.",
        PlanProblem.EndBeforeStart => "Das Enddatum liegt vor dem Startdatum.",
        PlanProblem.Overlap => OverlapText(plans.FindOverlapping(plan)!),
        PlanProblem.InvalidGoal => "Wochenziele sind ganze Zahlen ab 0.",
        PlanProblem.DayMissing => "Bitte lege mindestens einen Trainingstag an.",
        PlanProblem.DayNameMissing => "Bitte gib jedem Trainingstag einen Namen.",
        PlanProblem.DuplicateExercise => "Eine Übung darf je Trainingstag nur einmal vorkommen.",
        PlanProblem.InvalidTarget => "Sätze, Wiederholungen und Sekunden sind ganze Zahlen ab 1.",
        _ => null,
    };

    private static string OverlapText(TrainingPlan other) =>
        $"Der Zeitraum überschneidet sich mit „{other.Name}“ ({other.PeriodText()}).";
}
