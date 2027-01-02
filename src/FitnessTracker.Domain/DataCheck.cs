using FitnessTracker.Domain.Plans;
using FitnessTracker.Domain.Trainings;

namespace FitnessTracker.Domain;

public static class DataCheck
{
    public static bool IsComplete(AppData data, IReadOnlySet<string> catalogExerciseIds)
    {
        if (HasNullEntry(data))
        {
            return false;
        }

        var exerciseIds = data.OwnExercises.Exercises.Select(exercise => exercise.Id).Concat(catalogExerciseIds).ToHashSet();
        var typeIds = data.AllActivityTypes().Select(type => type.Id).ToHashSet();
        var plans = data.TrainingPlans.Plans;
        var days = data.TrainingDays.Days;
        var dayIds = days.Select(day => day.Id).ToHashSet();

        return data.OwnExercises.Exercises.All(exercise => !string.IsNullOrWhiteSpace(exercise.Name))
            && data.OwnActivityTypes.All(type => !string.IsNullOrWhiteSpace(type.Name))
            && plans.Select(plan => plan.Id).Distinct().Count() == plans.Count
            && plans.All(plan => data.TrainingPlans.Check(plan) is PlanProblem.None or PlanProblem.DayMissing)
            && plans.SelectMany(plan => plan.DayIds).All(dayIds.Contains)
            && dayIds.Count == days.Count
            && days.All(day => data.TrainingDays.Check(day) == DayProblem.None)
            && days.SelectMany(day => day.Targets()).All(target => exerciseIds.Contains(target.ExerciseId))
            && plans.SelectMany(plan => plan.Goals.Others).All(goal => typeIds.Contains(goal.TypeId))
            && data.Activities.All(activity => typeIds.Contains(activity.TypeId))
            && TrainingExercises(data).All(IsValid);
    }

    private static bool IsValid(TrainingExercise exercise) =>
        !string.IsNullOrWhiteSpace(exercise.Name)
        && exercise.Sets.Count > 0
        && exercise.Sets.All(set => set is not null && set.Amount >= 1 && set.Weight is null or >= 0)
        && (exercise.Alternative is null || IsValid(exercise.Alternative));

    private static IEnumerable<TrainingExercise> TrainingExercises(AppData data) => data.FinishedTrainings
        .SelectMany(training => training.Exercises)
        .Concat(data.RunningTraining?.Exercises ?? []);

    private static bool HasNullEntry(AppData data) =>
        data.OwnExercises.Exercises.Any(entry => entry is null)
        || data.OwnActivityTypes.Any(entry => entry is null)
        || data.Activities.Any(entry => entry is null)
        || data.ClearedHints?.Any(entry => entry is null) == true
        || data.FinishedTrainings.Any(training => training is null || training.Exercises.Any(entry => entry is null))
        || (data.RunningTraining?.Exercises.Any(entry => entry is null) ?? false)
        || data.TrainingPlans.Plans.Any(plan =>
            plan is null
            || plan.Goals.Others.Any(goal => goal is null)
            || plan.DayIds.Any(dayId => dayId is null))
        || data.TrainingDays.Days.Any(day => day is null || day.Exercises.Any(planned => planned?.Main is null));
}
