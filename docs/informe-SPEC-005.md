# Informe Técnico — SPEC-005: Pulido UX, Animaciones de Scroll e Interactividad

> **Propósito:** Documento didáctico que resume las mejoras visuales, animaciones ligeras y correcciones UX aplicadas tras revisar las capturas reales del sitio.

* **Spec de referencia:** `specs/005-pulido-ux-y-animaciones/spec.md`
* **Estado:** Implementada y validada

---

## 1. Qué se mejoró
1. **Eliminado el rectángulo tosco sobre `<h1>`:** `h1[tabindex="-1"]:focus { outline: none; }` evita que `FocusOnNavigate` dibuje un borde visual alrededor del titular al cambiar de ruta, manteniendo la accesibilidad para lectores de pantalla.
2. **Integración visual Hero y tarjetas:** Degradado radial suave en los bordes de la foto Hero sobre `#112217` y eliminación del doble marco en las tarjetas de altura y catálogo.
3. **Animaciones de scroll (`scrollEffects.js`):** `IntersectionObserver` nativo (`< 1.5 KB`) activa `.is-visible` en `[data-reveal]` para revelar secciones y hacer crecer proporcionalmente las barras de altura (`50 / 70 / 100 cm`), respetando `prefers-reduced-motion`.
4. **Diagrama anatómico interactivo (`AnatomyComparisonSection.razor`):** Botones accesibles (`01 Apilable`, `02 Sphagnum`, `03 Anclaje`) y filas de la tabla comparativa sincronizadas en hover/clic.
5. **Slot opcional de video real (`CareGuideSection.razor`):** Preparado con `ProductVideoPath` y `ProductVideoPosterPath` para cuando grabes un clip real de 5–8 seg con tu celular.
6. **Micro-interacciones en carrito (`MainLayout.razor` & `app.css`):** Pulso sutil (`450 ms`) en `Cotizar (N)` al agregar ítems y entrada suave del drawer móvil.
