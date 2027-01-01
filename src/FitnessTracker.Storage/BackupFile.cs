using System.Text.Json;
using FitnessTracker.Domain;

namespace FitnessTracker.Storage;

public enum BackupProblem
{
    None,
    Unreadable,
    Incomplete,
    NewerVersion,
    OlderVersion,
}

public sealed record BackupContent(BackupProblem Problem, AppData? Data = null, DateTimeOffset CreatedAt = default);

public static class BackupFile
{
    public const int FormatVersion = 2;

    public static string Write(AppData data, DateTimeOffset createdAt) =>
        JsonSerializer.Serialize(new Document(FormatVersion, createdAt, data), StoredJson.Options);

    public static BackupContent Read(string text, IReadOnlySet<string> catalogExerciseIds)
    {
        int version;
        try
        {
            using var json = JsonDocument.Parse(text);
            if (json.RootElement.ValueKind != JsonValueKind.Object
                || !json.RootElement.TryGetProperty("formatVersion", out var property)
                || property.ValueKind != JsonValueKind.Number
                || !property.TryGetInt32(out version))
            {
                return new(BackupProblem.Unreadable);
            }
        }
        catch (JsonException)
        {
            return new(BackupProblem.Unreadable);
        }

        if (version > FormatVersion)
        {
            return new(BackupProblem.NewerVersion);
        }

        if (version < FormatVersion)
        {
            return new(BackupProblem.OlderVersion);
        }

        try
        {
            var document = JsonSerializer.Deserialize<Document>(text, StoredJson.Strict)!;
            return DataCheck.IsComplete(document.Data, catalogExerciseIds)
                ? new(BackupProblem.None, document.Data, document.CreatedAt)
                : new(BackupProblem.Incomplete);
        }
        catch (JsonException)
        {
            return new(BackupProblem.Incomplete);
        }
    }

    private sealed record Document(int FormatVersion, DateTimeOffset CreatedAt, AppData Data);
}
