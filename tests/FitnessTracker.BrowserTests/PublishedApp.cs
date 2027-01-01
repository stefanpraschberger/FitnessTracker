using System.Diagnostics;
using System.Runtime.InteropServices;
using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

[CollectionDefinition(Name)]
public class PublishedAppCollection : ICollectionFixture<PublishedApp>
{
    public const string Name = "Published app";
}

public sealed class PublishedApp : IAsyncLifetime
{
    private readonly string _outputPath = Path.Combine(AppContext.BaseDirectory, "published-app");
    private IPlaywright? _playwright;

    public IBrowser Browser { get; private set; } = null!;

    public string WebRootPath => Path.Combine(_outputPath, "wwwroot");

    public async Task InitializeAsync()
    {
        await PublishAsync();
        _playwright = await Playwright.CreateAsync();
        Browser = await _playwright.Chromium.LaunchAsync(new()
        {
            Channel = "chrome",
            Args = ["--host-resolver-rules=MAP raw.githubusercontent.com ~NOTFOUND"],
        });
    }

    public async Task DisposeAsync()
    {
        if (Browser is not null)
        {
            await Browser.DisposeAsync();
        }

        _playwright?.Dispose();
    }

    private async Task PublishAsync()
    {
        if (Directory.Exists(_outputPath))
        {
            Directory.Delete(_outputPath, recursive: true);
        }

        var startInfo = new ProcessStartInfo(FindDotnet())
        {
            RedirectStandardOutput = true,
            WorkingDirectory = FindRepositoryRoot(),
        };
        foreach (var argument in new[] { "publish", "src/FitnessTracker.App", "-c", "Release", "-o", _outputPath })
        {
            startInfo.ArgumentList.Add(argument);
        }

        using var process = Process.Start(startInfo)!;
        var output = await process.StandardOutput.ReadToEndAsync();
        await process.WaitForExitAsync();

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException($"dotnet publish failed:{Environment.NewLine}{output}");
        }
    }

    private static string FindDotnet()
    {
        var fileName = OperatingSystem.IsWindows() ? "dotnet.exe" : "dotnet";
        return Path.GetFullPath(Path.Combine(RuntimeEnvironment.GetRuntimeDirectory(), "..", "..", "..", fileName));
    }

    private static string FindRepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (!File.Exists(Path.Combine(directory!.FullName, "FitnessTracker.slnx")))
        {
            directory = directory.Parent;
        }

        return directory.FullName;
    }
}
