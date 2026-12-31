namespace FitnessTracker.Domain.Plans;

public sealed record WeeklyGoals(int Gym, int Hiit, int Mobility)
{
    public static WeeklyGoals Default { get; } = new(3, 1, 3);
}
