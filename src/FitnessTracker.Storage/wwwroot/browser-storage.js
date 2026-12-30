export async function requestPersistence() {
    return await navigator.storage?.persist?.() ?? false;
}
