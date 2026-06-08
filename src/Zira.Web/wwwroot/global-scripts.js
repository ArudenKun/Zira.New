// Checks if the app-content-top-area is empty and if so, delete it
document.addEventListener('DOMContentLoaded', () => {
    const topArea = document.querySelector('.app-content-top-area');
    if (topArea) {
        // 1. Check if there is any actual readable text
        const hasText = topArea.textContent.trim().length > 0;

        // 2. Check for elements that are visual/interactive but might not have text (icons, images, inputs)
        const hasVisuals = topArea.querySelector('img, svg, i, button, input, select, textarea') !== null;

        // If it lacks both text and visual elements, it is functionally empty
        if (!hasText && !hasVisuals) {
            topArea.remove();
        }
    }
});