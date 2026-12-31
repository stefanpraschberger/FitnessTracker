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

    public IReadOnlyList<Exercise> Exercises => saved.Exercises;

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
        return new(catalog, new([.. saved.Exercises.Select(exercise =>
            exercise.Id == id ? exercise with { Name = name.Trim() } : exercise)]));
    }

    public ExerciseLibrary Describe(string id, string? description) =>
        throw new NotImplementedException("Not implemented");

    public ExerciseLibrary CountIn(string id, CountingMode mode) =>
        throw new NotImplementedException("Not implemented");

    public IReadOnlyList<Exercise> Search(string text) =>
        [.. Exercises.Where(exercise => exercise.Name.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase))];

    private void EnsureValidName(string name, string? renamedExerciseId = null)
    {
        var problem = CheckName(name, renamedExerciseId);
        if (problem != NameProblem.None)
        {
            throw new ArgumentException($"Invalid exercise name: {problem}.", nameof(name));
        }
    }
}
