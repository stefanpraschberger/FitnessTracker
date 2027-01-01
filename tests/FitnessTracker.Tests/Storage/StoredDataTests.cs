using Bunit;
using FitnessTracker.Storage;

namespace FitnessTracker.Tests.Storage;

public sealed class StoredDataTests
{
    private const string PublishedFormat =
        """
        {"ownExercises":{"exercises":[]},
         "trainingPlans":{"plans":[{"id":"winter","name":"Winter","start":"2027-01-01","end":"2027-03-01",
           "goals":{"gym":3,"hiit":1,"mobility":3},
           "days":[{"id":"push","name":"Push-Day","exercises":[
             {"main":{"exerciseId":"press","sets":3,"amount":10,"comment":null},"substitute":null}]}]}]},
         "finishedTrainings":[],
         "runningTraining":{"planId":"winter","dayId":"push","dayName":"Push-Day","date":"2027-01-15",
           "exercises":[{"exerciseId":"press","name":"Press","countingMode":"Repetitions",
             "sets":[{"amount":10,"weight":null}],"comment":null,"isDone":false}]}}
        """;

    [Fact]
    public async Task Data_stored_by_the_published_version_stays_readable()
    {
        using var context = new BunitContext();
        context.JSInterop.SetupModule("./_content/FitnessTracker.Storage/document-store.js")
            .Setup<string?>("read", "data").SetResult(PublishedFormat);

        var data = await new IndexedDbAppDataStore(context.JSInterop.JSRuntime).LoadAsync();

        Assert.Empty(data.TrainingPlans.Plans[0].Goals.Others);
        Assert.Empty(data.Activities);
        Assert.Empty(data.OwnActivityTypes);
        Assert.Null(data.LastBackup);
        Assert.Null(data.RunningTraining!.Exercises[0].Alternative);
    }
}
