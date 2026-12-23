# Plan Técnico — SPEC-005: Pulido UX, Animaciones de Scroll e Interactividad

1. **`wwwroot/js/scrollEffects.js` (Módulo ES ligero `< 1 KB`):**
   * `observeRevealElements()`: Usa `IntersectionObserver` (`threshold: 0.14`, `rootMargin: '0px 0px -40px 0px'`) sobre elementos `[data-reveal]` para agregar la clase `.is-visible` una sola vez (y desconectar cada observador), o marcarlos inmediatamente visibles si `prefers-reduced-motion: reduce` está activo o `IntersectionObserver` no existe.
2. **`wwwroot/css/app.css` (Bloque `/* INI SPEC-005 */` / `/* FIN SPEC-005 */` al final):**
   * `h1[tabindex="-1"]:focus { outline: none; }` (corrige el rectángulo tosco de `FocusOnNavigate` sin afectar controles interactivos).
   * Integración suave de `.hero-media` con máscara/gradiente radial hacia `#112217`.
   * Limpieza de doble borde en `.height-card-media` y `.product-card-media` (fondo unificado sin borde redundante).
   * Animaciones `[data-reveal]` (fade + `translateY(14px)` → `0`), crecimiento de `.height-ruler-fill` (`scaleY(0)` → `scaleY(1)` al ser `.is-visible`), y resaltado interactivo `.is-active-zone` en diagrama SVG + tabla comparativa.
   * Micro-animación `@keyframes cart-pulse` en `.btn-quote.is-pulsing` y `.mobile-cart-bar.is-pulsing`, más transición suave en `.cart-panel.cart-drawer-open`.
   * Todo movimiento condicionado a `@media (prefers-reduced-motion: no-preference)`.
3. **Componentes Razor:**
   * `Home.razor`: Invoca `observeRevealElements()` en `OnAfterRenderAsync` vía `IJSRuntime` (`IAsyncDisposable`).
   * `AnatomyComparisonSection.razor`: Estado `_activeZone` (`1`, `2`, `3` o `null`) enlazado a `@onmouseenter`, `@onclick` y teclado (`tabindex="0"`, `Enter`/`Space`) en las 3 zonas del diagrama SVG y las filas correspondientes de la tabla comparativa (`data-reveal`).
   * `CareGuideSection.razor`: Agrega `data-reveal` y un bloque condicional limpio preparado para video real (`ProductVideoPath` opcional; mientras sea `null`/vacío no renderiza `<video>` roto).
   * `HeightPreviewSection.razor`: Agrega `data-reveal` para animar la entrada y el crecimiento de la barra de altura.
   * `MainLayout.razor` & `Productos.razor`: Clase `.is-pulsing` breve (450 ms) cuando `CartState.TotalUnits` aumenta.
