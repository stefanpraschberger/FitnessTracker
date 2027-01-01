using FitnessTracker.Domain;
using FitnessTracker.Domain.Exercises;
using FitnessTracker.Storage;

namespace FitnessTracker.App.Catalog;

public sealed class ImageKeepingDataStore(IAppDataStore inner, IExerciseCatalog catalog, IImageCache cache) : IAppDataStore
{
    private readonly HashSet<string> _requested = [];

    public Task<AppData> LoadAsync() => inner.LoadAsync();

    public async Task SaveAsync(AppData data)
    {
        await inner.SaveAsync(data);
        _ = KeepImagesAsync(data);
    }

    public async Task KeepImagesAsync(AppData data)
    {
        try
        {
            var library = new ExerciseLibrary(await catalog.LoadAsync(), data.OwnExercises);
            string[] urls =
            [
                .. data.TrainingPlans.Plans
                    .SelectMany(plan => plan.Days)
                    .SelectMany(day => day.Targets())
                    .SelectMany(target => CatalogImages.UrlsFor(library.Find(target.ExerciseId)))
                    .Where(_requested.Add),
            ];
            if (urls.Length > 0)
            {
                await cache.KeepAsync(urls);
            }
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Exercise images could not be stored: {exception.Message}");
        }
    }
}
