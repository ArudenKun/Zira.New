(function() {
    const STORAGE_KEY = 'zira-theme';
    try {
        const storedTheme = localStorage.getItem(STORAGE_KEY);
        const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
        const resolvedTheme = storedTheme === 'auto' || !storedTheme
            ? (prefersDark ? 'dark' : 'light')
            : storedTheme;
        document.documentElement.setAttribute('data-bs-theme', resolvedTheme);
    } catch (e) {}
})();