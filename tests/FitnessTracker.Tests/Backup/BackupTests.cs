using System.Text.Json.Nodes;
using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Domain;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Domain.Plans;
using FitnessTracker.Domain.Trainings;
using FitnessTracker.Storage;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests.Backup;

public sealed class BackupTests : IDisposable
{
    private static readonly DateOnly Today = new(2027, 1, 15);

    private static readonly DateTimeOffset Now = new(2027, 1, 15, 12, 0, 0, TimeSpan.Zero);

    private static readonly IReadOnlySet<string> CatalogIds = new HashSet<string> { "press", "dips" };

    private readonly BunitContext _context = new();
    private readonly InMemoryAppDataStore _store = new();
    private readonly RecordingDownload _download = new();

    public BackupTests()
    {
        _context.Services.AddSingleton<IAppDataStore>(_store);
        _context.Services.AddSingleton<IAppResume>(new FakeAppResume());
        _context.Services.AddSingleton<IFileDownload>(_download);
        _context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(Today));
        _context.Services.AddSingleton<IExerciseCatalog>(
            new InMemoryExerciseCatalog(new Exercise("press", "Schulterdrücken"), new Exercise("dips", "Dips")));
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task AC025_export_contains_everything_including_the_running_training()
    {
        var data = Sample();
        await _store.SaveAsync(data);
        var page = _context.Render<BackupPage>();

        page.Find("#export").Click();

        Assert.Equal("fitnesstracker-2027-01-15.json", _download.FileName);
        var content = BackupFile.Read(_download.Content!, CatalogIds);
        Assert.Equal(BackupProblem.None, content.Problem);
        Assert.Equal(Now, content.CreatedAt);
        Assert.Equal(
            BackupFile.Write(data with { LastBackup = Today }, Now),
            BackupFile.Write(content.Data!, content.CreatedAt));
        Assert.Equal(Today, _store.Data.LastBackup);
    }

    [Theory]
    [InlineData(null, true)]
    [InlineData("2027-01-07", true)]
    [InlineData("2027-01-08", false)]
    public async Task AC028_home_reminds_after_more_than_seven_days_without_backup(string? lastBackup, bool reminds)
    {
        await _store.SaveAsync(Sample() with { LastBackup = lastBackup is null ? null : DateOnly.Parse(lastBackup) });

        var home = _context.Render<Home>();

        Assert.Equal(reminds, home.FindAll("#backup-reminder").Count == 1);
    }

    [Fact]
    public void AC028_no_reminder_without_plans_or_trainings()
    {
        Assert.False(AppData.Empty.NeedsBackup(Today));
    }

    [Fact]
    public async Task AC026_confirmed_import_replaces_all_data()
    {
        await _store.SaveAsync(AppData.Empty with { Activities = [new("old", "hiit", Today)] });
        var data = Sample();
        var page = Upload(BackupFile.Write(data, Now));

        page.Find("#import-confirm").Click();

        Assert.Equal(BackupFile.Write(data, Now), BackupFile.Write(_store.Data, Now));
        Assert.Equal("Push-Day", _store.Data.RunningTraining?.DayName);
    }

    [Fact]
    public async Task AC052_confirmation_names_both_dates_and_warns()
    {
        await _store.SaveAsync(Sample() with { Activities = [new("new", "hiit", new(2027, 1, 20))] });

        var text = Upload(BackupFile.Write(Sample(), Now)).Find("[data-testid=confirm]").TextContent;

        Assert.Contains("15.01.2027", text);
        Assert.Contains("20.01.2027", text);
        Assert.Contains("älter", text);
        Assert.Contains("laufende Training", text);
    }

    [Fact]
    public async Task AC027_declined_import_changes_nothing()
    {
        await _store.SaveAsync(AppData.Empty);
        var before = _store.Data;
        var page = Upload(BackupFile.Write(Sample(), Now));

        page.Find("#import-cancel").Click();

        Assert.Same(before, _store.Data);
        Assert.Empty(page.FindAll("#import-confirm"));
    }

    [Theory]
    [InlineData("kein json", "unlesbar")]
    [InlineData("{}", "unlesbar")]
    [InlineData("""{"formatVersion":2,"createdAt":"2027-01-15T12:00:00Z","data":{}}""", "unvollständig")]
    public void AC027_broken_file_is_rejected_with_the_reason(string text, string reason)
    {
        var before = _store.Data;

        var page = Upload(text);

        Assert.Contains(reason, page.Find("[role=alert]").TextContent);
        Assert.Empty(page.FindAll("#import-confirm"));
        Assert.Same(before, _store.Data);
    }

    [Theory]
    [InlineData("data.trainingPlans.plans.0.name")]
    [InlineData("data.trainingDays.days.0.exercises.0.main.sets")]
    [InlineData("data.finishedTrainings.0.date")]
    [InlineData("data.finishedTrainings.0.exercises.0.sets.0.amount")]
    [InlineData("data.ownExercises.exercises.0.name")]
    [InlineData("data.activities.0.typeId")]
    public void AC027_missing_mandatory_value_rejects_the_whole_file(string path)
    {
        var file = JsonNode.Parse(BackupFile.Write(Sample(), Now))!;
        var steps = path.Split('.');
        var node = steps[..^1].Aggregate(file, (current, step) =>
            int.TryParse(step, out var index) ? current[index]! : current[step]!);
        Assert.True(node.AsObject().Remove(steps[^1]));

        Assert.Equal(BackupProblem.Incomplete, BackupFile.Read(file.ToJsonString(), CatalogIds).Problem);
    }

    [Fact]
    public void AC027_reference_to_something_missing_rejects_the_whole_file()
    {
        var unknownExercise = BackupFile.Write(Sample(), Now);
        var unknownType = BackupFile.Write(Sample() with { Activities = [new("1", "swimming", Today)] }, Now);

        Assert.Equal(BackupProblem.Incomplete, BackupFile.Read(unknownExercise, new HashSet<string>()).Problem);
        Assert.Equal(BackupProblem.Incomplete, BackupFile.Read(unknownType, CatalogIds).Problem);
    }

    [Fact]
    public void AC053_file_of_a_newer_version_is_rejected()
    {
        var file = JsonNode.Parse(BackupFile.Write(Sample(), Now))!;
        file["formatVersion"] = BackupFile.FormatVersion + 1;

        var page = Upload(file.ToJsonString());

        Assert.Contains("neueren Version", page.Find("[role=alert]").TextContent);
        Assert.Empty(page.FindAll("#import-confirm"));
    }

    [Fact]
    public void AC129_backup_of_an_older_version_is_rejected_as_a_whole()
    {
        var before = _store.Data;

        var page = Upload("""{"formatVersion":1,"createdAt":"2027-01-15T12:00:00Z","data":{"activities":[]}}""");

        Assert.Contains("älteren Version", page.Find("[role=alert]").TextContent);
        Assert.Empty(page.FindAll("#import-confirm"));
        Assert.Same(before, _store.Data);
    }

    [Fact]
    public void AC130_days_assignments_and_notes_survive_even_with_an_emptied_expired_plan()
    {
        var sample = Sample();
        var training = sample.FinishedTrainings[0];
        var data = sample with
        {
            TrainingPlans = new([.. sample.TrainingPlans.Plans, new("old", "Alt", new(2026, 1, 1), new(2026, 2, 1), WeeklyGoals.Default, [])]),
            FinishedTrainings = [training with { Exercises = [training.Exercises[0] with { Note = "mehr" }] }],
        };

        var content = BackupFile.Read(BackupFile.Write(data, Now), CatalogIds);

        Assert.Equal(BackupProblem.None, content.Problem);
        Assert.Equal(["push"], content.Data!.TrainingPlans.Plans[0].DayIds);
        Assert.Equal("Push-Day", content.Data.TrainingDays.Find("push")!.Name);
        Assert.Equal("mehr", content.Data.FinishedTrainings[0].Exercises[0].Note);
    }

    [Fact]
    public void AC027_AC130_plan_with_an_unknown_training_day_rejects_the_whole_file()
    {
        var file = BackupFile.Write(Sample() with { TrainingDays = TrainingDays.Empty }, Now);

        Assert.Equal(BackupProblem.Incomplete, BackupFile.Read(file, CatalogIds).Problem);
    }

    private IRenderedComponent<BackupPage> Upload(string text)
    {
        var page = _context.Render<BackupPage>();
        page.FindComponent<InputFile>().UploadFiles(InputFileContent.CreateFromText(text, "sicherung.json"));
        return page;
    }

    [Fact]
    public void AC144_range_survives_a_backup_and_may_be_missing()
    {
        var day = Sample().TrainingDays.Days[0];
        var ranged = Sample() with
        {
            TrainingDays = new([day with { Exercises = [new(new("press", 3, 10) { MaxAmount = 12 })] }]),
        };
        var json = JsonNode.Parse(BackupFile.Write(Sample(), Now))!;
        var planned = json["data"]!["trainingDays"]!["days"]![0]!["exercises"]![0]!;
        Assert.True(planned["main"]!.AsObject().Remove("maxAmount"));
        Assert.True(planned["substitute"]!.AsObject().Remove("maxAmount"));

        foreach (var list in new[] { json["data"]!["finishedTrainings"]![0]!["exercises"]!, json["data"]!["runningTraining"]!["exercises"]! })
        {
            Assert.True(list[0]!.AsObject().Remove("target"));
        }

        Assert.Equal(12, BackupFile.Read(BackupFile.Write(ranged, Now), CatalogIds).Data!.TrainingDays.Days[0].Exercises[0].Main.MaxAmount);
        Assert.Equal(BackupProblem.None, BackupFile.Read(json.ToJsonString(), CatalogIds).Problem);
    }

    [Fact]
    public void AC317_backup_keeps_cleared_hints_and_may_lack_them()
    {
        var data = Sample() with { ClearedHints = [new("press", "t", Today)] };
        var json = JsonNode.Parse(BackupFile.Write(Sample(), Now))!;
        Assert.True(json["data"]!.AsObject().Remove("clearedHints"));

        Assert.Equal(data.ClearedHints, BackupFile.Read(BackupFile.Write(data, Now), CatalogIds).Data!.ClearedHints);
        Assert.Equal(BackupProblem.None, BackupFile.Read(json.ToJsonString(), CatalogIds).Problem);
    }

    private static AppData Sample()
    {
        var exercise = new TrainingExercise("own", "Meine Übung", CountingMode.Repetitions, [new(10, 20)]) { IsDone = true };
        return AppData.Empty with
        {
            OwnExercises = new([new("own", "Meine Übung")]),
            TrainingPlans = new(
            [
                new("winter", "Winter", new(2027, 1, 1), new(2027, 3, 1), WeeklyGoals.Default,
                    ["push"]),
            ]),
            TrainingDays = new([new("push", "Push-Day") { Exercises = [new(new("press", 3, 10), new("own", 2, 8))] }]),
            FinishedTrainings = [new("winter", "push", new(2027, 1, 14)) { DayName = "Push-Day", Exercises = [exercise] }],
            RunningTraining = new("winter", "push", "Push-Day", Today, [exercise]),
            OwnActivityTypes = [new("swim", "Schwimmen")],
            Activities = [new("1", "swim", Today)],
        };
    }

    private sealed class RecordingDownload : IFileDownload
    {
        public string? FileName { get; private set; }

        public string? Content { get; private set; }

        public Task SaveAsync(string fileName, string content)
        {
            (FileName, Content) = (fileName, content);
            return Task.CompletedTask;
        }
    }
}
