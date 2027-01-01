using FitnessTracker.Domain.Activities;

namespace FitnessTracker.Domain.Plans;

public sealed record ActivityGoal(string TypeId, int Goal);

public sealed record WeeklyGoals(int Gym, int Hiit, int Mobility)
{
    public static WeeklyGoals Default { get; } = new(3, 1, 3);

    public IReadOnlyList<ActivityGoal> Others { get; init; } = [];

    public int? For(string typeId) => typeId switch
    {
        ActivityType.HiitId => Hiit,
        ActivityType.MobilityId => Mobility,
        _ => Others.FirstOrDefault(goal => goal.TypeId == typeId)?.Goal,
    };
}
