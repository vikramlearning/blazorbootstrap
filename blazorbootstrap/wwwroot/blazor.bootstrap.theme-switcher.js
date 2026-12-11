// THEMES
const STORAGE_KEY = "blazorbootstrap-theme";
const DEFAULT_THEME = "light";
const LIGHT_THEME = "light";
const DARK_THEME = "dark";
const SYSTEM_THEME = "system";

const state = {
    chosenTheme: SYSTEM_THEME, // light|dark|system
    appliedTheme: DEFAULT_THEME // light|dark
};

const showActiveTheme = () => {
    let themeIndicatorEls = document.querySelectorAll(".blazorbootstrap-theme-indicator>i");
    if (themeIndicatorEls.length > 0) {
        themeIndicatorEls.forEach((el, index) => {
            if (state.chosenTheme === SYSTEM_THEME
                && state.chosenTheme !== state.appliedTheme) {
                el.className = "bi bi-circle-half";
            }
            else if (state.appliedTheme === LIGHT_THEME) {
                el.className = "bi bi-sun-fill";
            } else if (state.appliedTheme === DARK_THEME) {
                el.className = "bi bi-moon-stars-fill";
            } else {
                el.className = "bi bi-circle-half";
            }
        });
    }

    let themeSwitcherItemEls = document.querySelectorAll(".blazorbootstrap-theme-item>button");
    if (themeSwitcherItemEls) {
        themeSwitcherItemEls.forEach((el) => {
            const bsThemeValue = el.dataset.bsThemeValue;
            const iEl = el.querySelector(".bi.bi-check2");
            if (state.chosenTheme === bsThemeValue) {
                el.classList.add("active");
                if (iEl)
                    iEl.classList.remove("d-none");
            } else {
                el.classList.remove("active");
                if (iEl)
                    iEl.classList.add("d-none");
            }
        });
    }
};

// Every ThemeSwitcher on the page (by element id), so each toggle's accessible name follows the page-wide theme.
const switchers = new Map();

const systemThemeQuery = window.matchMedia(`(prefers-color-scheme: ${DARK_THEME})`);

const removeSwitcher = (key, dotNetHelper) => {
    if (switchers.get(key) === dotNetHelper)
        switchers.delete(key);
};

const notifyChosenTheme = () => {
    switchers.forEach((dotNetHelper, key) => {
        // A disposed switcher (or a disconnected circuit) can throw or reject; it is removed.
        try {
            dotNetHelper.invokeMethodAsync("OnChosenThemeChangedJS", state.chosenTheme)
                .catch(() => removeSwitcher(key, dotNetHelper));
        } catch {
            removeSwitcher(key, dotNetHelper);
        }
    });
};

const notifyThemeChanged = (dotNetHelper) => {
    // A disposed switcher (or a disconnected circuit) rejects; there is nothing to update then. The switcher is not
    // removed here: OnThemeChangedJS runs the app's OnThemeChanged handler, and a handler that throws once must not
    // drop a live switcher. notifyChosenTheme and disposeTheme remove switchers.
    try {
        dotNetHelper.invokeMethodAsync("OnThemeChangedJS", state.appliedTheme).catch(() => { });
    } catch {
        // ignore
    }
};

const applyTheme = (theme, save) => {
    state.chosenTheme = theme;
    state.appliedTheme = theme;

    if (theme === SYSTEM_THEME) {
        state.appliedTheme = systemThemeQuery.matches ? DARK_THEME : LIGHT_THEME;
    }

    document.documentElement.setAttribute("data-bs-theme", state.appliedTheme);
    if (save) {
        window.localStorage.setItem(STORAGE_KEY, state.chosenTheme);
    }
    showActiveTheme();
};

export function setTheme(dotNetHelper, theme, save = true) {
    applyTheme(theme, save);
    notifyChosenTheme();
    if (dotNetHelper)
        notifyThemeChanged(dotNetHelper);
};

// One listener for the page: while the chosen theme is Auto, follow the OS theme and tell every switcher (each raises
// its OnThemeChanged); an explicit Light or Dark choice stays.
let isFollowingSystemTheme = false;

const followSystemTheme = () => {
    if (isFollowingSystemTheme)
        return;
    isFollowingSystemTheme = true;

    systemThemeQuery.addEventListener("change", () => {
        if (state.chosenTheme !== SYSTEM_THEME)
            return;

        applyTheme(SYSTEM_THEME, true); // the chosen theme stays Auto, so only the applied theme is sent
        switchers.forEach((dotNetHelper) => notifyThemeChanged(dotNetHelper));
    });
};

export function initializeTheme(dotNetHelper, elementId = null) {
    // Keyed by element id so dispose can remove it. Without an id (a ThemeSwitcher without an Id) the key is the .NET
    // reference's script wrapper, which a later call cannot match; that entry is removed when an OnChosenThemeChangedJS
    // call to it fails (on the next theme choice).
    if (dotNetHelper)
        switchers.set(elementId ?? dotNetHelper, dotNetHelper);

    const localTheme = window.localStorage.getItem(STORAGE_KEY);
    if (localTheme) {
        setTheme(dotNetHelper, localTheme, false);
    } else {
        setTheme(dotNetHelper, SYSTEM_THEME);
    }

    followSystemTheme();
}

/**
 * Removes a disposed ThemeSwitcher, so the script no longer calls it.
 *
 * @param {string} elementId The ThemeSwitcher element id passed to initializeTheme.
 */
export function disposeTheme(elementId) {
    switchers.delete(elementId);
}
