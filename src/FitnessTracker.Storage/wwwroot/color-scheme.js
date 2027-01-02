(function () {
    const storageKey = 'fitness-tracker.color-scheme';
    const deviceDark = window.matchMedia('(prefers-color-scheme: dark)');

    function savedChoice() {
        try {
            return window.localStorage.getItem(storageKey);
        } catch (error) {
            return null;
        }
    }

    function apply() {
        const choice = savedChoice();
        const scheme = choice === 'light' || choice === 'dark' ? choice : (deviceDark.matches ? 'dark' : 'light');
        document.documentElement.setAttribute('data-bs-theme', scheme);
    }

    apply();
    deviceDark.addEventListener('change', apply);
})();
