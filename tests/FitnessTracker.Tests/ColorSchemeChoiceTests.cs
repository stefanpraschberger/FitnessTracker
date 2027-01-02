using Bunit;
using FitnessTracker.App.Components;
using FitnessTracker.Domain;
using FitnessTracker.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace FitnessTracker.Tests;

public sealed class ColorSchemeChoiceTests
{
    private static readonly DateTimeOffset Now = new(2027, 1, 15, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void AC401_shows_the_three_choices_and_marks_the_saved_one()
    {
        using var context = new BunitContext();
        context.Services.AddSingleton<IColorSchemeStore>(new InMemoryColorSchemeStore("dark"));

        var choice = context.Render<ColorSchemeChoice>();

        Assert.Equal(["Wie das Gerät", "Hell", "Dunkel"], choice.FindAll("label").Select(label => label.TextContent.Trim()));
        Assert.True(choice.Find("input[value='dark']").HasAttribute("checked"));
        Assert.False(choice.Find("input[value='light']").HasAttribute("checked"));
    }

    [Fact]
    public void AC402_choosing_saves_the_choice_and_marks_it()
    {
        using var context = new BunitContext();
        var store = new InMemoryColorSchemeStore();
        context.Services.AddSingleton<IColorSchemeStore>(store);
        var choice = context.Render<ColorSchemeChoice>();

        choice.Find("input[value='dark']").Change(true);

        Assert.Equal("dark", store.Choice);
        Assert.True(choice.Find("input[value='dark']").HasAttribute("checked"));
    }

    [Fact]
    public void AC407_failed_save_keeps_the_choice_applied_and_the_page_usable()
    {
        using var context = new BunitContext();
        context.Services.AddSingleton<IColorSchemeStore>(new InMemoryColorSchemeStore { FailsOnSave = true });
        var choice = context.Render<ColorSchemeChoice>();

        choice.Find("input[value='light']").Change(true);

        Assert.True(choice.Find("input[value='light']").HasAttribute("checked"));
        choice.Find("input[value='device']").Change(true);
        Assert.True(choice.Find("input[value='device']").HasAttribute("checked"));
    }

    [Fact]
    public void AC408_backup_does_not_contain_the_colour_scheme()
    {
        var json = BackupFile.Write(AppData.Empty, Now);

        Assert.DoesNotContain("scheme", json, StringComparison.OrdinalIgnoreCase);
    }
}
