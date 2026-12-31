using FitnessTracker.Domain.Plans;

namespace FitnessTracker.App.Pages;

public static class PlanTexts
{
    public const string DatesMissing = "Bitte gib Start- und Enddatum an.";

    public static string PeriodText(this TrainingPlan plan) => $"{plan.Start:d} – {plan.End:d}";

    public static string? ProblemText(this TrainingPlans plans, TrainingPlan plan) => plans.Check(plan) switch
    {
        PlanProblem.NameMissing => "Bitte gib dem Plan einen Namen.",
        PlanProblem.EndBeforeStart => "Das Enddatum liegt vor dem Startdatum.",
        PlanProblem.Overlap => OverlapText(plans.FindOverlapping(plan)!),
        PlanProblem.InvalidGoal => "Wochenziele sind ganze Zahlen ab 0.",
        PlanProblem.DayMissing => "Bitte lege mindestens einen Trainingstag an.",
        PlanProblem.DayNameMissing => "Bitte gib jedem Trainingstag einen Namen.",
        _ => null,
    };

    private static string OverlapText(TrainingPlan other) =>
        $"Der Zeitraum überschneidet sich mit „{other.Name}“ ({other.PeriodText()}).";
}
