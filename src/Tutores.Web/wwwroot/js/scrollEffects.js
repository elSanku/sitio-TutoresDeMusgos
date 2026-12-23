//INI SPEC-005
let activeObserver = null;
let scrollHandler = null;
let rafPending = false;
//INI SPEC-009
let headerScrollHandler = null;
let headerRafPending = false;

function syncHeaderScrolledState() {
    if (typeof document === 'undefined' || typeof window === 'undefined') {
        return;
    }

    const header = document.querySelector('.site-header');
    if (header) {
        const scrollY = Math.max(0, window.scrollY || document.documentElement.scrollTop || 0);
        header.classList.toggle('is-scrolled', scrollY > 36);
    }
}

export function initHeaderScroll() {
    if (typeof window === 'undefined') {
        return;
    }

    if (!headerScrollHandler) {
        headerScrollHandler = () => {
            if (!headerRafPending) {
                headerRafPending = true;
                window.requestAnimationFrame(() => {
                    headerRafPending = false;
                    syncHeaderScrolledState();
                });
            }
        };

        window.addEventListener('scroll', headerScrollHandler, { passive: true });
    }

    syncHeaderScrolledState();
}

export function resetWindowScroll() {
    if (typeof window !== 'undefined') {
        window.scrollTo({ top: 0, left: 0, behavior: 'auto' });
    }

    if (typeof document !== 'undefined') {
        const header = document.querySelector('.site-header');
        header?.classList.remove('is-scrolled');
    }
}

export function disposeHeaderScroll() {
    if (headerScrollHandler && typeof window !== 'undefined') {
        window.removeEventListener('scroll', headerScrollHandler);
    }

    headerScrollHandler = null;
    headerRafPending = false;

    if (typeof document !== 'undefined') {
        const header = document.querySelector('.site-header');
        header?.classList.remove('is-scrolled');
    }
}
//FIN SPEC-009

export function observeRevealElements() {
    if (typeof document === 'undefined') {
        return;
    }

    const targets = Array.from(document.querySelectorAll('[data-reveal]'));
    const prefersReduced = typeof window !== 'undefined'
        && typeof window.matchMedia === 'function'
        && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    if (prefersReduced || typeof IntersectionObserver === 'undefined') {
        targets.forEach((el) => el.classList.add('is-visible'));
        return;
    }

    //INI SPEC-009
    const vh = typeof window !== 'undefined' ? (window.innerHeight || 0) : 0;
    targets.forEach((el) => {
        if (!el.classList.contains('is-visible')) {
            const rect = el.getBoundingClientRect();
            if (vh > 0 && rect.top < vh * 0.94 && rect.bottom > 0) {
                el.classList.add('is-visible');
            }
        }
    });

    document.documentElement.classList.add('has-reveal-js');
    const pendingTargets = Array.from(document.querySelectorAll('[data-reveal]:not(.is-visible)'));

    if (pendingTargets.length > 0) {
        if (!activeObserver) {
            activeObserver = new IntersectionObserver(
                (entries, observer) => {
                    for (const entry of entries) {
                        if (entry.isIntersecting) {
                            entry.target.classList.add('is-visible');
                            observer.unobserve(entry.target);
                        }
                    }
                },
                { threshold: 0.12, rootMargin: '0px 0px -32px 0px' }
            );
        }

        pendingTargets.forEach((el) => activeObserver.observe(el));
    }
    //FIN SPEC-009

    initScrollDrivenEffects();
}

function initScrollDrivenEffects() {
    if (typeof window === 'undefined' || scrollHandler) {
        return;
    }

    const updateOnScroll = () => {
        rafPending = false;
        const doc = document.documentElement;
        const maxScroll = Math.max(1, doc.scrollHeight - window.innerHeight);
        const scrollY = Math.max(0, window.scrollY || doc.scrollTop || 0);
        const progress = Math.min(1, scrollY / maxScroll);

        doc.style.setProperty('--scroll-progress', progress.toFixed(4));
        //INI SPEC-009: Estado .is-scrolled de .site-header movido a initHeaderScroll().
        //FIN SPEC-009

        const hero = document.querySelector('.hero');
        if (hero) {
            const heroRect = hero.getBoundingClientRect();
            const heroSpan = Math.max(1, heroRect.height);
            const heroRatio = Math.min(1, Math.max(0, -heroRect.top / heroSpan));
            hero.style.setProperty('--hero-parallax', heroRatio.toFixed(4));
        }

        const anatomy = document.querySelector('.anatomy-section');
        if (anatomy) {
            const rect = anatomy.getBoundingClientRect();
            const vh = Math.max(1, window.innerHeight);
            const centerOffset = (rect.top + rect.height * 0.5 - vh * 0.5) / vh;
            const clamped = Math.min(1, Math.max(-1, centerOffset));
            anatomy.style.setProperty('--anatomy-parallax', clamped.toFixed(4));
        }

        // INI SPEC-006: Cálculo de --care-progress retirado; CareGuideSection usa data-reveal accesible.
        // FIN SPEC-006
    };

    scrollHandler = () => {
        if (!rafPending) {
            rafPending = true;
            window.requestAnimationFrame(updateOnScroll);
        }
    };

    window.addEventListener('scroll', scrollHandler, { passive: true });
    updateOnScroll();
}

export function disposeRevealObserver() {
    if (activeObserver) {
        activeObserver.disconnect();
        activeObserver = null;
    }

    if (scrollHandler && typeof window !== 'undefined') {
        window.removeEventListener('scroll', scrollHandler);
        scrollHandler = null;
    }
    //INI SPEC-009
    rafPending = false;
    //FIN SPEC-009

    if (typeof document !== 'undefined') {
        document.documentElement.style.removeProperty('--scroll-progress');
        //INI SPEC-009
        document.documentElement.classList.remove('has-reveal-js');
        //FIN SPEC-009
    }
}
//FIN SPEC-005
