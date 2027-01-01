const cacheName = 'exercise-images';

export async function keep(urls) {
    const cache = await caches.open(cacheName);
    for (const url of urls) {
        try {
            if (await cache.match(url)) {
                continue;
            }

            const response = await fetch(url);
            if (response.ok) {
                await cache.put(url, response);
            }
        } catch (error) {
            console.warn(`Image could not be stored: ${url}`, error);
        }
    }
}
