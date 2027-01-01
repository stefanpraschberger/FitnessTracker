using System.Globalization;

namespace FitnessTracker.Domain.Activities;

public sealed record ActivityKind(string Id, string Name, string ShortName, int Position)
{
    public const string GymId = "gym";

    private static readonly string[] _builtInShortNames = ["H", "M", "L", "B", "S"];

    public static IReadOnlyList<ActivityKind> For(IEnumerable<ActivityType> ownTypes)
    {
        List<ActivityKind> kinds =
        [
            new(GymId, "Gym", "G", 0),
            .. ActivityType.BuiltIn.Select((type, index) => new ActivityKind(type.Id, type.Name, _builtInShortNames[index], index + 1)),
        ];
        var taken = kinds.Select(kind => kind.ShortName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var type in ownTypes)
        {
            var shortName = ShortNamesFor(type.Name).First(taken.Add);
            kinds.Add(new(type.Id, type.Name, shortName, kinds.Count));
        }

        return kinds;
    }

    private static IEnumerable<string> ShortNamesFor(string name)
    {
        var text = new StringInfo(name);
        for (var length = 1; length <= text.LengthInTextElements; length++)
        {
            var start = text.SubstringByTextElements(0, length);
            if (!char.IsWhiteSpace(start[^1]))
            {
                yield return start;
            }
        }

        for (var number = 2; ; number++)
        {
            yield return $"{name}{number}";
        }
    }
}
