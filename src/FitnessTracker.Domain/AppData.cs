using FitnessTracker.Domain.Activities;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Domain.Trainings;

namespace FitnessTracker.Domain;

public sealed record AppData
{
    public static AppData Empty { get; } = new();

    public SavedExercises OwnExercises { get; init; } = SavedExercises.Empty;

    public TrainingDays TrainingDays { get; init; } = TrainingDays.Empty;

    public TrainingPlans TrainingPlans { get; init; } = TrainingPlans.Empty;

    public IReadOnlyList<FinishedTraining> FinishedTrainings { get; init; } = [];

    public RunningTraining? RunningTraining { get; init; }

    public IReadOnlyList<Activity> Activities { get; init; } = [];

    public IReadOnlyList<ActivityType> OwnActivityTypes { get; init; } = [];

    public bool ShowsUpdateNotice { get; init; }

    public DateOnly? LastBackup { get; init; }

    public IReadOnlyList<ClearedHint>? ClearedHints { get; init; }

    public bool NeedsBackup(DateOnly today) =>
        (TrainingPlans.Plans.Count > 0 || FinishedTrainings.Count > 0 || RunningTraining is not null)
        && (LastBackup is not { } last || today.DayNumber - last.DayNumber > 7);

    public DateOnly? LastEntryDate()
    {
        DateOnly[] dates =
        [
            .. FinishedTrainings.Select(training => training.Date),
            .. Activities.Select(activity => activity.Date),
            .. RunningTraining is null ? Array.Empty<DateOnly>() : [RunningTraining.Date],
        ];
        return dates.Length == 0 ? null : dates.Max();
    }

    public IEnumerable<ActivityType> AllActivityTypes() => [.. ActivityType.BuiltIn, .. OwnActivityTypes];

    public AppData AddActivity(string typeId, DateOnly date, DateOnly today)
    {
        if (date > today)
        {
            throw new ArgumentException($"Activity date is in the future: {date}.", nameof(date));
        }

        return this with { Activities = [.. Activities, new(Guid.NewGuid().ToString(), typeId, date)] };
    }

    public AppData RemoveActivity(string activityId) =>
        this with { Activities = [.. Activities.Where(activity => activity.Id != activityId)] };

    public NameProblem CheckActivityTypeName(string name)
    {
        var trimmed = name.Trim();
        if (trimmed.Length == 0)
        {
            return NameProblem.Empty;
        }

        var isTaken = AllActivityTypes().Any(type => string.Equals(type.Name, trimmed, StringComparison.OrdinalIgnoreCase))
            || string.Equals(trimmed, "Gym", StringComparison.OrdinalIgnoreCase);
        return isTaken ? NameProblem.Duplicate : NameProblem.None;
    }

    public AppData AddActivityType(string id, string name)
    {
        var problem = CheckActivityTypeName(name);
        if (problem != NameProblem.None)
        {
            throw new ArgumentException($"Invalid activity type name: {problem}.", nameof(name));
        }

        return this with { OwnActivityTypes = [.. OwnActivityTypes, new(id, name.Trim())] };
    }

    public IReadOnlyList<TrainingDay> DaysOf(TrainingPlan plan) =>
        [.. plan.DayIds.Select(TrainingDays.Find).OfType<TrainingDay>()];

    public DateOnly? LastTrainedOn(string dayId) => FinishedTrainings
        .Where(training => training.DayId == dayId && training.HasDoneExercise())
        .Max(training => (DateOnly?)training.Date);

    public bool CanStart(string dayId, DateOnly date) =>
        TrainingPlans.ActiveOn(date)?.DayIds.Contains(dayId) == true && TrainingDays.Find(dayId)?.Exercises.Count > 0;

    public AppData StartTraining(string dayId, ExerciseLibrary library, DateOnly today)
    {
        EnsureNoRunningTraining();
        if (!CanStart(dayId, today))
        {
            throw new InvalidOperationException($"Training day cannot be started: {dayId}.");
        }

        var plan = TrainingPlans.ActiveOn(today)!;
        var day = TrainingDays.Find(dayId)!;
        return this with
        {
            RunningTraining = RunningTraining.Start(plan, day, library, HistoryFor(today, today), today),
        };
    }

    public AppData AddExercise(string exerciseId, ExerciseLibrary library, DateOnly today)
    {
        var running = RequireRunningTraining();
        return this with
        {
            RunningTraining = running.Add(exerciseId, library, HistoryFor(running.Date, today)),
        };
    }

    public AppData FinishTraining()
    {
        var running = RequireRunningTraining();
        if (!running.Exercises.Any(exercise => exercise.IsDone))
        {
            return DiscardTraining();
        }

        var finished = new FinishedTraining(running.PlanId, running.DayId, running.Date)
        {
            DayName = running.DayName,
            Exercises = [.. running.Exercises.SelectMany(WithNotedAlternative)],
        };
        return this with { FinishedTrainings = [.. FinishedTrainings, finished], RunningTraining = null };
    }

    public AppData DiscardTraining() => this with { RunningTraining = null };

    public AppData ClearHint(string exerciseId, DateOnly today)
    {
        var shown = HistoryFor(RequireRunningTraining().Date, today).ShownHint(exerciseId);
        return shown is null
            ? this
            : this with { ClearedHints = [.. (ClearedHints ?? []).Where(hint => hint.ExerciseId != exerciseId), shown] };
    }

    public AppData DeletePlan(string planId) =>
        this with { TrainingPlans = new([.. TrainingPlans.Plans.Where(plan => plan.Id != planId)]) };

    public IReadOnlyList<TrainingPlan> PlansKeepingDay(string dayId, DateOnly today) =>
        [.. TrainingPlans.Plans.Where(plan => plan.End >= today && plan.DayIds.Contains(dayId))];

    public AppData DeleteDay(string dayId, DateOnly today)
    {
        if (PlansKeepingDay(dayId, today).Count > 0)
        {
            throw new InvalidOperationException($"Training day is still assigned: {dayId}.");
        }

        return this with
        {
            TrainingDays = TrainingDays.Remove(dayId),
            TrainingPlans = new([.. TrainingPlans.Plans.Select(plan => plan.RemoveDay(dayId))]),
        };
    }

    public AppData DeleteExercise(string exerciseId)
    {
        if (TrainingDays.Containing(exerciseId).Count > 0)
        {
            throw new InvalidOperationException($"Exercise is still part of a training day: {exerciseId}.");
        }

        return this with { OwnExercises = new([.. OwnExercises.Exercises.Where(exercise => exercise.Id != exerciseId)]) };
    }

    public AppData StartPastTraining(DateOnly date, string dayId, ExerciseLibrary library, DateOnly today)
    {
        EnsureNoRunningTraining();
        if (date >= today || !CanStart(dayId, date))
        {
            throw new InvalidOperationException($"Training day cannot be backfilled on {date}: {dayId}.");
        }

        var plan = TrainingPlans.ActiveOn(date)!;
        var day = TrainingDays.Find(dayId)!;
        return this with
        {
            RunningTraining = RunningTraining.Start(plan, day, library, HistoryFor(date, today), date),
        };
    }

    public AppData ChangeFinishedTraining(string trainingId, TrainingExercise changed) => this with
    {
        FinishedTrainings = [.. FinishedTrainings.Select(training => training.Id == trainingId
            ? training with
            {
                Exercises = [.. training.Exercises.Select(exercise => exercise.ExerciseId == changed.ExerciseId ? changed : exercise)],
            }
            : training)],
    };

    public AppData DeleteFinishedTraining(string trainingId) =>
        this with { FinishedTrainings = [.. FinishedTrainings.Where(training => training.Id != trainingId)] };

    public TrainingHistory HistoryFor(DateOnly trainingDate, DateOnly today) => new(
        trainingDate < today
            ? [.. FinishedTrainings.Where(training => training.Date < trainingDate)]
            : FinishedTrainings,
        ClearedHints);

    private static IEnumerable<TrainingExercise> WithNotedAlternative(TrainingExercise exercise)
    {
        yield return exercise with { Alternative = null };
        if (exercise.Alternative is { Note: not null } noted)
        {
            yield return noted with { IsDone = false };
        }
    }

    private RunningTraining RequireRunningTraining() =>
        RunningTraining ?? throw new InvalidOperationException("No training is running.");

    private void EnsureNoRunningTraining()
    {
        if (RunningTraining is not null)
        {
            throw new InvalidOperationException("A training is already running.");
        }
    }
}
