using System.Text.Json;
using System.Text.Json.Nodes;
using FitnessTracker.Domain;

namespace FitnessTracker.Storage;

internal static class OldData
{
    private static readonly string[] _removed = ["trainingPlans", "finishedTrainings", "runningTraining", "lastBackup"];

    public static bool IsOld(JsonObject document) => !document.ContainsKey("trainingDays");

    public static AppData WithoutPlansAndTrainings(JsonObject document)
    {
        var hadPlansOrTrainings = document["trainingPlans"]?["plans"] is JsonArray { Count: > 0 }
            || document["finishedTrainings"] is JsonArray { Count: > 0 }
            || document["runningTraining"] is not null;
        foreach (var name in _removed)
        {
            document.Remove(name);
        }

        return document.Deserialize<AppData>(StoredJson.Options)! with { ShowsUpdateNotice = hadPlansOrTrainings };
    }
}
