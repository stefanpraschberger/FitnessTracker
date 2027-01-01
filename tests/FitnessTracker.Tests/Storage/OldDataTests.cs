using Bunit;
using FitnessTracker.App.Pages;
using FitnessTracker.App.Catalog;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace FitnessTracker.Tests.Storage;

public sealed class OldDataTests : IDisposable
{
    private const string OldData =
        """
        {"ownExercises":{"exercises":[{"id":"own","name":"Wandsitz","countingMode":"Seconds"}]},
         "trainingPlans":{"plans":[{"id":"winter","name":"Winter","start":"2027-01-01","end":"2027-03-01",
           "goals":{"gym":3,"hiit":1,"mobility":3},
           "days":[{"id":"push","name":"Push-Day","exercises":[
             {"main":{"exerciseId":"press","sets":3,"amount":10,"comment":null},"substitute":null}]}]}]},
         "finishedTrainings":[{"planId":"winter","dayId":"push","date":"2027-01-04","id":"1","dayName":"Push-Day","exercises":[]}],
         "runningTraining":{"planId":"winter","dayId":"push","dayName":"Push-Day","date":"2027-01-15",
           "exercises":[{"exerciseId":"press","name":"Press","countingMode":"Repetitions",
             "sets":[{"amount":10,"weight":null}],"comment":null,"isDone":false}]},
         "activities":[{"id":"a","typeId":"swim","date":"2027-01-03"}],
         "ownActivityTypes":[{"id":"swim","name":"Schwimmen"}],
         "lastBackup":"2027-01-14"}
        """;

    private readonly BunitContext _context = new();

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC128_AC137_old_plans_and_trainings_are_removed_and_the_rest_stays()
    {
        var (store, module) = Store(OldData);

        var data = await store.LoadAsync();

        Assert.Empty(data.TrainingPlans.Plans);
        Assert.Empty(data.FinishedTrainings);
        Assert.Null(data.RunningTraining);
        Assert.Null(data.LastBackup);
        Assert.True(data.ShowsUpdateNotice);
        var exercise = Assert.Single(data.OwnExercises.Exercises);
        Assert.Equal(("Wandsitz", CountingMode.Seconds), (exercise.Name, exercise.CountingMode));
        Assert.Equal("swim", Assert.Single(data.Activities).TypeId);
        Assert.Equal("Schwimmen", Assert.Single(data.OwnActivityTypes).Name);
        var written = (string)Assert.Single(module.Invocations["write"]).Arguments[1]!;
        Assert.Contains("\"trainingDays\"", written);
        Assert.DoesNotContain("Winter", written);
    }

    [Fact]
    public async Task AC135_failed_save_leaves_the_old_data_for_the_next_start()
    {
        var (store, module) = Store(OldData, new JSException("Storage is full."));

        var data = await store.LoadAsync();

        Assert.Empty(data.TrainingPlans.Plans);
        Assert.Single(module.Invocations["write"]);
        await store.LoadAsync();
        Assert.Equal(2, module.Invocations["write"].Count);
    }

    [Theory]
    [InlineData("""{"trainingDays":{"days":[]},"trainingPlans":{"plans":[]},"finishedTrainings":[{"planId":"p","dayId":"d","date":"2027-01-04","id":"1"}]}""")]
    public async Task AC128_new_data_is_never_removed(string json)
    {
        var (store, module) = Store(json);

        Assert.Single((await store.LoadAsync()).FinishedTrainings);
        Assert.Empty(module.Invocations["write"]);
    }

    [Fact]
    public async Task AC128_old_data_without_plans_and_trainings_needs_no_notice()
    {
        var (store, _) = Store("""{"ownExercises":{"exercises":[{"id":"own","name":"Wandsitz"}]},"trainingPlans":{"plans":[]},"finishedTrainings":[]}""");

        var data = await store.LoadAsync();

        Assert.False(data.ShowsUpdateNotice);
        Assert.Single(data.OwnExercises.Exercises);
    }

    [Fact]
    public async Task AC136_notice_stays_on_the_start_page_until_it_is_closed()
    {
        var store = new InMemoryAppDataStore();
        await store.SaveAsync(AppData.Empty with { ShowsUpdateNotice = true });
        _context.Services.AddSingleton<IAppDataStore>(store);
        _context.Services.AddSingleton<IAppResume>(new FakeAppResume());
        _context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog());
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(new DateOnly(2027, 1, 15)));
        Assert.Single(_context.Render<Home>().FindAll("#update-notice"));
        var home = _context.Render<Home>();
        Assert.Contains("Pläne und Trainings", home.Find("#update-notice").TextContent);
        Assert.Contains("Aktivitäten", home.Find("#update-notice").TextContent);

        home.Find("#update-notice-close").Click();

        Assert.Empty(home.FindAll("#update-notice"));
        Assert.Empty(_context.Render<Home>().FindAll("#update-notice"));
    }

    private (IndexedDbAppDataStore Store, BunitJSModuleInterop Module) Store(string json, Exception? writeError = null)
    {
        var module = _context.JSInterop.SetupModule("./_content/FitnessTracker.Storage/document-store.js");
        module.Setup<string?>("read", "data").SetResult(json);
        var write = module.SetupVoid("write", _ => true);
        if (writeError is null)
        {
            write.SetVoidResult();
        }
        else
        {
            write.SetException(writeError);
        }

        return (new IndexedDbAppDataStore(_context.JSInterop.JSRuntime), module);
    }
}
