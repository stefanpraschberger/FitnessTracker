using FitnessTracker.Domain.Exercises;

namespace FitnessTracker.App.Catalog;

public static class CatalogImages
{
    private const string BaseUrl =
        "https://raw.githubusercontent.com/yuhonas/free-exercise-db/a304abf2afcf2d2e89db658431f2a1ae52b5ebf1/exercises/";

    public static IReadOnlyList<string> UrlsFor(Exercise? exercise) => exercise?.OriginalName is null
        ? []
        : [$"{BaseUrl}{exercise.Id}/0.jpg", $"{BaseUrl}{exercise.Id}/1.jpg"];
}
