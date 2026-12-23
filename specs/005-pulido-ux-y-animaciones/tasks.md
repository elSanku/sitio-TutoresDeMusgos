# Tareas — SPEC-005: Pulido UX, Animaciones de Scroll e Interactividad

- [x] **T1. Crear `wwwroot/js/scrollEffects.js` (`IntersectionObserver`) y reglas CSS base `SPEC-005` en `app.css` (quitar outline en `h1`, integrar Hero y limpiar doble marco en tarjetas).** RF-1, RF-2, RF-3, RNF-1
  - Hecho cuando: `scrollEffects.js` existe, `app.css` incluye las reglas `SPEC-005` preservando `SPEC-001`–`SPEC-004` y `CoreCompile` compila limpio.

- [ ] **T2. Hacer interactivo `AnatomyComparisonSection.razor` (diagrama SVG <-> tabla comparativa) y agregar slot opcional de video real + `data-reveal` en `CareGuideSection.razor`, `HeightPreviewSection.razor` y `Home.razor`.** RF-3, RF-4, RF-5
  - Hecho cuando: seleccionar/hover en una zona del SVG resalta la fila correspondiente, las secciones animan al hacer scroll y `CareGuideSection` soporta video real opcional sin mostrar elementos rotos.

- [ ] **T3. Agregar pulso visual en `MainLayout.razor` (`Cotizar (N)`) y transición suave del drawer móvil en `app.css`.** RF-6, RNF-1
  - Hecho cuando: al agregar productos en `/productos`, `Cotizar (N)` pulsa brevemente y el drawer móvil abre/cierra con transición suave respetando `prefers-reduced-motion`.

- [x] **T4. Validar en vivo con `chrome-devtools` (`/`, `/productos`, `/contacto`, `/404`), correr `dotnet build`/`test`/`publish` y generar `docs/informe-SPEC-005.html` y `.md`.** RNF-2
  - Hecho cuando: todas las vistas están verificadas sin outline en `<h1>`, con scroll reveal activo, `103/103` pruebas en verde y `dist/` publicado.
