//INI SPEC-003
//INI SPEC-009
const CART_STORAGE_KEY = 'el_wn_tutores_cart_v1';
const LEGACY_CART_STORAGE_KEY = 'musgo_vivo_cart_v1';
//FIN SPEC-009
const DESKTOP_BREAKPOINT_PX = 992;
const ON_DRAWER_ESCAPE = 'OnDrawerEscapeRequested';
const FOCUSABLE_SELECTOR = [
    'a[href]',
    'button:not([disabled])',
    'input:not([disabled]):not([type="hidden"])',
    'select:not([disabled])',
    'textarea:not([disabled])',
    '[tabindex]:not([tabindex="-1"])'
].join(', ');

let drawerAbortController = null;

function isDesktopViewport() {
    return typeof window !== 'undefined' && window.innerWidth >= DESKTOP_BREAKPOINT_PX;
}

function getFocusableElements(container) {
    if (!container) {
        return [];
    }

    return Array.from(container.querySelectorAll(FOCUSABLE_SELECTOR)).filter((el) => {
        if (el.getClientRects().length === 0) {
            return false;
        }
        return window.getComputedStyle(el).visibility !== 'hidden';
    });
}

function cleanupDrawerListeners() {
    if (drawerAbortController) {
        drawerAbortController.abort();
        drawerAbortController = null;
    }
}

export function getCart() {
    try {
        //INI SPEC-009
        return window.localStorage.getItem(CART_STORAGE_KEY)
            ?? window.localStorage.getItem(LEGACY_CART_STORAGE_KEY);
        //FIN SPEC-009
    } catch {
        return null;
    }
}

export function setCart(json) {
    try {
        window.localStorage.setItem(CART_STORAGE_KEY, String(json ?? '[]'));
        return true;
    } catch {
        return false;
    }
}

export function openWhatsApp(url) {
    if (!url) {
        return false;
    }

    try {
        const win = window.open(url, '_blank', 'noopener,noreferrer');
        return win !== null;
    } catch {
        return false;
    }
}

export function scrollToProduct(slug) {
    if (!slug || typeof document === 'undefined') {
        return;
    }

    try {
        const escapedSlug = typeof CSS !== 'undefined' && typeof CSS.escape === 'function'
            ? CSS.escape(slug)
            : String(slug).replace(/["\\]/g, '\\$&');
        const target = document.querySelector(`[data-product-slug="${escapedSlug}"]`);
        if (target && typeof target.scrollIntoView === 'function') {
            const prefersReduced = typeof window !== 'undefined'
                && typeof window.matchMedia === 'function'
                && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
            target.scrollIntoView({ behavior: prefersReduced ? 'auto' : 'smooth', block: 'center' });
        }
    } catch {
        // Sin acción si el selector o desplazamiento no están disponibles
    }
}

export function isDesktop() {
    return isDesktopViewport();
}

export function focusCartPanel(panelId) {
    if (typeof document === 'undefined' || !panelId) {
        return;
    }

    const panel = document.getElementById(panelId);
    if (panel && typeof panel.focus === 'function') {
        panel.focus({ preventScroll: false });
    }
}

export function setBodyScrollLocked(locked) {
    if (typeof document === 'undefined' || !document.body) {
        return;
    }

    if (locked && !isDesktopViewport()) {
        document.body.style.overflow = 'hidden';
    } else {
        document.body.style.overflow = '';
    }
}

export function activateDrawerFocus(drawerId, dotNetRef = null) {
    if (typeof document === 'undefined' || !drawerId) {
        return;
    }

    cleanupDrawerListeners();

    const drawer = document.getElementById(drawerId);
    if (!drawer) {
        return;
    }

    setBodyScrollLocked(true);

    const focusables = getFocusableElements(drawer);
    if (focusables.length > 0) {
        focusables[0].focus({ preventScroll: true });
    } else if (drawer.tabIndex >= 0 || drawer.hasAttribute('tabindex')) {
        drawer.focus({ preventScroll: true });
    }

    drawerAbortController = new AbortController();
    const { signal } = drawerAbortController;

    document.addEventListener('keydown', async (event) => {
        if (event.key === 'Escape') {
            event.preventDefault();
            if (dotNetRef) {
                try {
                    await dotNetRef.invokeMethodAsync(ON_DRAWER_ESCAPE);
                } catch {
                    // Circuito desconectado o referencia liberada
                }
            } else {
                deactivateDrawerFocus(null);
            }
            return;
        }

        if (event.key !== 'Tab') {
            return;
        }

        const currentFocusables = getFocusableElements(drawer);
        if (currentFocusables.length === 0) {
            event.preventDefault();
            if (drawer.tabIndex >= 0 || drawer.hasAttribute('tabindex')) {
                drawer.focus({ preventScroll: true });
            }
            return;
        }

        const first = currentFocusables[0];
        const last = currentFocusables[currentFocusables.length - 1];
        const active = document.activeElement;

        if (event.shiftKey) {
            if (active === first || !drawer.contains(active)) {
                event.preventDefault();
                last.focus();
            }
        } else if (active === last || !drawer.contains(active)) {
            event.preventDefault();
            first.focus();
        }
    }, { signal });

    window.addEventListener('resize', async () => {
        if (isDesktopViewport()) {
            setBodyScrollLocked(false);
            cleanupDrawerListeners();
            if (dotNetRef) {
                try {
                    await dotNetRef.invokeMethodAsync(ON_DRAWER_ESCAPE);
                } catch {
                    // Circuito desconectado o referencia liberada
                }
            }
        }
    }, { signal });
}

export function deactivateDrawerFocus(triggerId = null) {
    cleanupDrawerListeners();
    setBodyScrollLocked(false);

    if (!triggerId || typeof document === 'undefined') {
        return;
    }

    const trigger = document.getElementById(triggerId) || document.getElementById('header-cart-trigger');
    if (trigger && typeof trigger.focus === 'function') {
        trigger.focus({ preventScroll: true });
    }
}
//FIN SPEC-003
