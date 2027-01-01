using Microsoft.Playwright;

namespace FitnessTracker.BrowserTests;

internal static class StoredDocument
{
    public static Task ReplaceAsync(IPage page, string json) => page.EvaluateAsync(
        """
        json => new Promise(resolve => {
            const open = indexedDB.open('fitness-tracker');
            open.onsuccess = () => {
                const transaction = open.result.transaction('documents', 'readwrite');
                transaction.objectStore('documents').put(json, 'data');
                transaction.oncomplete = () => { open.result.close(); resolve(); };
            };
        })
        """,
        json);
}
