using FitnessTracker.Domain.Exercises;

namespace FitnessTracker.App.Pages;

public static class NameProblemMessages
{
    public static string? ToMessage(this NameProblem problem) => problem switch
    {
        NameProblem.Empty => "Bitte gib einen Namen ein.",
        NameProblem.Duplicate => "Es gibt schon eine Übung mit diesem Namen.",
        _ => null,
    };
}
