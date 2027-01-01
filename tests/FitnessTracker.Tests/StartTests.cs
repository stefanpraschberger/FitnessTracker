using System.Reflection;
using Bunit;
using FitnessTracker.App.Catalog;
using FitnessTracker.App.Pages;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests;

public class StartTests
{
    [Fact]
    public void Domain_references_only_the_base_class_library()
    {
        var references = Assembly.Load("FitnessTracker.Domain")
            .GetReferencedAssemblies()
            .Select(assembly => assembly.Name!);

        Assert.All(references, name => Assert.StartsWith("System.", name));
    }

    [Fact]
    public void Home_shows_the_app_name()
    {
        using var context = new BunitContext();
        context.Services.AddSingleton<IAppDataStore>(new InMemoryAppDataStore());
        context.Services.AddSingleton<IAppResume>(new FakeAppResume());
        context.Services.AddSingleton<IExerciseCatalog>(new InMemoryExerciseCatalog());
        context.Services.AddSingleton<TimeProvider>(new FixedTimeProvider(new DateOnly(2027, 1, 15)));

        var home = context.Render<Home>();

        Assert.Equal("FitnessTracker", home.Find("h1").TextContent);
    }
}
