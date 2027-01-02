using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.History;

public sealed class SecondsTests
{
    [Fact]
    public async Task AC037_training_and_record_show_seconds()
    {
        using var context = new BunitContext();
        var store = new InMemoryAppDataStore();
        context.Services.AddSingleton<IAppDataStore>(store);
        context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(new DateOnly(2027, 1, 15)));
        context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog());
        await store.SaveAsync(AppData.Empty with
        {
            RunningTraining = new("winter", "push", "Push-Day", new(2027, 1, 15),
                [new("plank", "Plank", CountingMode.Seconds, [new(45, null), new(45, null), new(45, null)])]),
        });
        var training = context.Render<TrainingPage>();
        Assert.Equal("45", training.Find("input[aria-label='Sek. Satz 3']").GetAttribute("value"));
        training.Find("#exercise-1-done").Click();
        training.Find("#finish").Click();

        var record = context.Render<TrainingDetailsPage>(
            parameters => parameters.Add(p => p.Id, store.Data.FinishedTrainings[0].Id));

        Assert.Equal("45", record.Find("input[aria-label='Sek. Satz 3']").GetAttribute("value"));
    }
}
