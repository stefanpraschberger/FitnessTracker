namespace FitnessTracker.Domain.Exercises;

public enum NameProblem
{
    None,
    Empty,
    Duplicate,
}

public sealed record ExerciseLibrary(IReadOnlyList<Exercise> Exercises)
{
    public static ExerciseLibrary Empty { get; } = new([]);

    public NameProblem CheckName(string name, Guid? renamedExerciseId = null)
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

    public ExerciseLibrary Add(Guid id, string name)
    {
        EnsureValidName(name);
        return new([.. Exercises, new Exercise(id, name.Trim())]);
    }

    public ExerciseLibrary Rename(Guid id, string name)
    {
        EnsureValidName(name, id);
        return new([.. Exercises.Select(exercise =>
            exercise.Id == id ? exercise with { Name = name.Trim() } : exercise)]);
    }

    public IReadOnlyList<Exercise> Search(string text) =>
        [.. Exercises.Where(exercise => exercise.Name.Contains(text.Trim(), StringComparison.OrdinalIgnoreCase))];

    private void EnsureValidName(string name, Guid? renamedExerciseId = null)
    {
        var problem = CheckName(name, renamedExerciseId);
        if (problem != NameProblem.None)
        {
            throw new ArgumentException($"Invalid exercise name: {problem}.", nameof(name));
        }
    }
}
