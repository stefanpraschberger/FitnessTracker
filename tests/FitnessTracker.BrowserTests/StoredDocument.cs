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

    public static Task WaitUntilAsync(IPage page, string condition) => page.WaitForFunctionAsync(
        $$"""
        () => new Promise(resolve => {
            const open = indexedDB.open('fitness-tracker');
            open.onsuccess = () => {
                const request = open.result.transaction('documents').objectStore('documents').get('data');
                request.onsuccess = () => {
                    open.result.close();
                    const data = JSON.parse(request.result);
                    resolve({{condition}});
                };
            };
        })
        """);
}
