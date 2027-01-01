using System.Globalization;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;

namespace FitnessTracker.App.Pages;

public static class PlanTexts
{
    public const string DatesMissing = "Bitte gib Start- und Enddatum an.";

    public const string InvalidNumber = "Bitte gib eine ganze Zahl ab 1 ein.";

    public static string TargetText(this ExerciseLibrary library, ExerciseTarget target) =>
        $"{library.Find(target.ExerciseId)?.Name ?? "Unbekannte Übung"}: {library.AmountText(target)}";

    public static string CountText(this TrainingDay day) => day.Exercises.Count switch
    {
        0 => "noch ohne Übungen",
        1 => "1 Übung",
        var count => $"{count} Übungen",
    };

    public static string AlreadyPlannedText(this Exercise exercise) =>
        $"{exercise.Name} ist an diesem Trainingstag schon als Haupt- oder Ersatzübung eingetragen.";

    public static string DateText(this DateOnly date) => date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

    public static string ShortDateText(this DateOnly date, DateOnly today) =>
        date.Year == today.Year ? date.ToString("dd.MM.", CultureInfo.InvariantCulture) : date.DateText();

    public static string PeriodText(this TrainingPlan plan) => $"{plan.Start.DateText()} – {plan.End.DateText()}";

    public static string? ProblemText(this TrainingPlans plans, TrainingPlan plan) => plans.Check(plan) switch
    {
        PlanProblem.NameMissing => "Bitte gib dem Plan einen Namen.",
        PlanProblem.EndBeforeStart => "Das Enddatum liegt vor dem Startdatum.",
        PlanProblem.Overlap => OverlapText(plans.FindOverlapping(plan)!),
        PlanProblem.InvalidGoal => "Wochenziele sind ganze Zahlen ab 0.",
        PlanProblem.DayMissing => "Bitte weise dem Plan mindestens einen Trainingstag zu.",
        PlanProblem.DuplicateDay => "Ein Trainingstag darf je Plan nur einmal vorkommen.",
        _ => null,
    };

    public static string? ToMessage(this DayProblem problem) => problem switch
    {
        DayProblem.NameMissing => "Bitte gib dem Trainingstag einen Namen.",
        DayProblem.DuplicateName => "Es gibt schon einen Trainingstag mit diesem Namen.",
        DayProblem.DuplicateExercise => "Eine Übung darf je Trainingstag nur einmal vorkommen.",
        DayProblem.InvalidTarget => "Sätze, Wiederholungen und Sekunden sind ganze Zahlen ab 1.",
        DayProblem.InvalidRange => "Die obere Grenze darf nicht kleiner als die untere sein.",
        _ => null,
    };

    public static string AmountText(this ExerciseLibrary library, ExerciseTarget target) =>
        $"{target.Sets} × {RangeText(target.Amount, target.MaxAmount)} {library.Find(target.ExerciseId).UnitText()}";

    public static string UnitText(this Exercise? exercise) => (exercise?.CountingMode ?? CountingMode.Repetitions).UnitText();

    public static string UnitText(this CountingMode mode) => mode == CountingMode.Seconds ? "Sek." : "Wdh.";

    public static string RangeText(int min, int? max) => max > min ? $"{min}–{max}" : $"{min}";

    private static string OverlapText(TrainingPlan other) =>
        $"Der Zeitraum überschneidet sich mit „{other.Name}“ ({other.PeriodText()}).";
}
