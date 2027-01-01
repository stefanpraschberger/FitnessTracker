export function subscribe(subscription) {
    const notify = () => {
        if (document.visibilityState === 'visible') {
            subscription.invokeMethodAsync('ResumedAsync');
        }
    };
    document.addEventListener('visibilitychange', notify);
    return { stop: () => document.removeEventListener('visibilitychange', notify) };
}
