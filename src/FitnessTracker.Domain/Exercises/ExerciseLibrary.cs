namespace FitnessTracker.Domain.Exercises;

public enum NameProblem
{
    None,
    Empty,
    Duplicate,
}

public sealed class ExerciseLibrary(IReadOnlyList<Exercise> catalog, SavedExercises saved)
{
    public static ExerciseLibrary Empty { get; } = new([], SavedExercises.Empty);

    public SavedExercises Saved => saved;

    public IReadOnlyList<Exercise> Exercises { get; } = Merge(catalog, saved);

    public Exercise? Find(string id) => Exercises.FirstOrDefault(exercise => exercise.Id == id);

    public NameProblem CheckName(string name, string? renamedExerciseId = null)
    {
        var trimmed = name.Trim();
        if (trimmed.Length == 0)
        {
            return NameProblem.Empty;
        }

        var isTaken = Exercises.Any(exercise =>
            exercise.Id != renamedExerciseId
            && string.Equals(exercise.Name, trimmed, StringComparison.OrdinalIgnoreCase));

        return isTaken ? NameProblem.Duplicate : NameProblem.None;
    }

    public ExerciseLibrary Add(string id, string name)
    {
        EnsureValidName(name);
        return new(catalog, new([.. saved.Exercises, new Exercise(id, name.Trim())]));
    }

    public ExerciseLibrary Rename(string id, string name)
    {
        EnsureValidName(name, id);
        return Change(id, exercise => exercise with { Name = name.Trim() });
    }

    public ExerciseLibrary Describe(string id, string? description) =>
        Change(id, exercise => exercise with
        {
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
        });

    public ExerciseLibrary CountIn(string id, CountingMode mode) =>
        Change(id, exercise => exercise with { CountingMode = mode });

    public IReadOnlyList<Exercise> Search(string text)
    {
        var trimmed = text.Trim();
        return [.. Exercises.Where(exercise => Matches(exercise.Name, trimmed) || Matches(exercise.OriginalName, trimmed))];
    }

    private static bool Matches(string? name, string text) =>
        name is not null && name.Contains(text, StringComparison.OrdinalIgnoreCase);

    private static IReadOnlyList<Exercise> Merge(IReadOnlyList<Exercise> catalog, SavedExercises saved)
    {
        var savedIds = saved.Exercises.Select(exercise => exercise.Id).ToHashSet();
        return [.. catalog
            .Where(exercise => !savedIds.Contains(exercise.Id))
            .Concat(saved.Exercises)
            .OrderBy(exercise => exercise.Name, StringComparer.CurrentCultureIgnoreCase)];
    }

    private ExerciseLibrary Change(string id, Func<Exercise, Exercise> change)
    {
        var current = Find(id) ?? throw new ArgumentException($"Unknown exercise: {id}.", nameof(id));
        var changed = change(current);
        var others = saved.Exercises.Where(exercise => exercise.Id != id);
        return new(catalog, new(catalog.Contains(changed) ? [.. others] : [.. others, changed]));
    }

    private void EnsureValidName(string name, string? renamedExerciseId = null)
    {
        var problem = CheckName(name, renamedExerciseId);
        if (problem != NameProblem.None)
        {
            throw new ArgumentException($"Invalid exercise name: {problem}.", nameof(name));
        }
    }
}
