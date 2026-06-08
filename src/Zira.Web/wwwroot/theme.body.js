$(function () {
    const STORAGE_KEY = 'zira-theme';

    const getStoredTheme = () => localStorage.getItem(STORAGE_KEY);

    const setStoredTheme = (theme) => localStorage.setItem(STORAGE_KEY, theme);

    const prefersDark = () => window.matchMedia('(prefers-color-scheme: dark)').matches;

    const getPreferredTheme = () => {
        const stored = getStoredTheme();
        if (stored) return stored;
        return 'auto'; // Default to auto if nothing is stored
    };

    const setTheme = (theme) => {
        const resolved = theme === 'auto' ? (prefersDark() ? 'dark' : 'light') : theme;
        $('html').attr('data-bs-theme', resolved);
    };

    const showActiveTheme = (theme) => {
        // Remove active states from all dropdown options
        const $toggles = $('[data-bs-theme-value]');
        $toggles.removeClass('active').attr('aria-pressed', 'false');
        $toggles.find('.bi-check-lg').addClass('d-none');

        // Apply active state to the currently selected option
        const $active = $(`[data-bs-theme-value="${theme}"]`);
        if ($active.length) {
            $active.addClass('active').attr('aria-pressed', 'true');
            $active.find('.bi-check-lg').removeClass('d-none');
        }

        // Sync the topbar trigger icon
        $('[data-lte-theme-icon]').each(function () {
            const $icon = $(this);
            $icon.toggleClass('d-none', $icon.attr('data-lte-theme-icon') !== theme);
        });
    };

    // Initialize the UI on page load
    showActiveTheme(getPreferredTheme());

    // Watch for OS-level theme changes
    window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', () => {
        const stored = getStoredTheme();
        if (!stored || stored === 'auto') {
            setTheme('auto');
            showActiveTheme('auto');
        }
    });

    // Bind click events to theme toggles
    $('[data-bs-theme-value]').on('click', function () {
        const theme = $(this).attr('data-bs-theme-value');
        setStoredTheme(theme);
        setTheme(theme);
        showActiveTheme(theme);
    });
});