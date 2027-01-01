namespace FitnessTracker.Domain.Activities;

public sealed record ActivityType(string Id, string Name)
{
    public const string HiitId = "hiit";

    public const string MobilityId = "mobility";

    public static IReadOnlyList<ActivityType> BuiltIn { get; } =
    [
        new(HiitId, "HIIT"),
        new(MobilityId, "Dehnung/Mobilität"),
        new("running", "Laufen"),
        new("mtb", "MTB"),
        new("skiing", "Skifahren"),
    ];
}

public sealed record Activity(string Id, string TypeId, DateOnly Date);
