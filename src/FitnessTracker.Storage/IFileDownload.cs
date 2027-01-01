namespace FitnessTracker.Storage;

public interface IFileDownload
{
    Task SaveAsync(string fileName, string content);
}
