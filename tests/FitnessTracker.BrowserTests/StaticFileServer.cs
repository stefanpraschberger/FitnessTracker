using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Logging;

namespace FitnessTracker.BrowserTests;

public sealed class StaticFileServer : IAsyncDisposable
{
    private const string GitHubPagesPath = "/FitnessTracker";

    private readonly WebApplication _app;

    private StaticFileServer(WebApplication app) => _app = app;

    public string Url => $"{_app.Urls.First().Replace("127.0.0.1", "localhost")}{GitHubPagesPath}/";

    public static async Task<StaticFileServer> StartAsync(string webRootPath)
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0");

        var app = builder.Build();
        var files = new PhysicalFileProvider(webRootPath);
        app.Map(GitHubPagesPath, site =>
        {
            site.UseDefaultFiles(new DefaultFilesOptions { FileProvider = files });
            site.UseStaticFiles(new StaticFileOptions { FileProvider = files, ServeUnknownFileTypes = true });
        });
        await app.StartAsync();

        return new StaticFileServer(app);
    }

    public ValueTask DisposeAsync() => _app.DisposeAsync();
}
