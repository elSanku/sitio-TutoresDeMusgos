# Spec 005 — Pulido UX, Animaciones de Scroll e Interactividad (SPEC-005)

Estado: implementada
Reglas SSOT cubiertas: RN-06, DESIGN.md (ENERGY 3 / RHYTHM 3 / MOTION 2)

## Contexto y objetivo
Tras revisar las capturas reales de la Versión 1.0, se identificaron detalles visuales toscos (anillo de foco en `<h1>` al navegar, doble marco en tarjetas de escala, corte abrupto en la imagen Hero) y oportunidades de elevar la experiencia editorial mediante animaciones de scroll ligeras (`IntersectionObserver`), conexión interactiva entre el diagrama anatómico y la tabla comparativa, soporte preparado para video real del producto y micro-interacciones en el carrito.

## Requisitos funcionales (EARS)
* **RF-1 (Limpieza visual y foco):** EL SISTEMA eliminará el contorno visual accidental sobre encabezados `<h1>` enfocados programáticamente al navegar, manteniendo accesibilidad para lectores de pantalla y preservando el foco visible por teclado en todos los controles interactivos.
* **RF-2 (Hero y tarjetas sin doble marco):** EL SISTEMA integrará suavemente los bordes de la fotografía Hero sobre el fondo verde selva (`#112217`) y eliminará el doble recuadro interno en las tarjetas de escala de alturas (`50`, `70`, `100` cm) y productos.
* **RF-3 (Animaciones de scroll `MOTION 2`):** CUANDO las secciones de `/` entren en el viewport del usuario, EL SISTEMA ejecutará transiciones suaves de aparición y crecimiento proporcional de las barras de altura (`50 / 70 / 100 cm`), desactivadas automáticamente si el usuario prefiere movimiento reducido.
* **RF-4 (Diagrama anatómico interactivo):** CUANDO el usuario pase el puntero o seleccione una zona del diagrama anatómico (`01` Apilable, `02` Cámara *Sphagnum*, `03` Base de anclaje), EL SISTEMA resaltará la fila correspondiente en la tabla comparativa (y viceversa), operando tanto con ratón/táctil como con teclado.
* **RF-5 (Slot opcional de video real):** EL SISTEMA dejará preparado un componente/slot opcional de video corto (`MP4/WebM` con `poster`, `muted`, `playsinline`) en la guía de uso de `/` que permanezca oculto hasta que exista un archivo de video real configurado, sin inventar videos falsos con IA.
* **RF-6 (Micro-interacciones en `/productos`):** CUANDO se agregue o modifique un ítem en el carrito, EL SISTEMA aplicará un pulso visual sutil en `Cotizar (N)` / barra móvil y una transición suave al abrir el drawer móvil.

## Requisitos no funcionales
* **RNF-1:** Cero incremento significativo de peso en JS/CSS (`IntersectionObserver` nativo en `< 1.5 KB`), cero dependencias externas y respeto estricto de `@media (prefers-reduced-motion: reduce)`.
* **RNF-2:** Mantener `0` errores de compilación, `103/103` pruebas xUnit en verde y `0` overflow horizontal en `360px` y `1280px`.

## Criterios de finalización (DoD)
* Cambios implementados con marcas `SPEC-005` preservando `SPEC-001`–`SPEC-004`.
* `dotnet build`, `dotnet test` y `dotnet publish` en verde.
* Verificación visual en vivo con `chrome-devtools` (`/` y `/productos`) confirmando ausencia de contorno en `<h1>`, interactividad de diagrama/escala y cero errores de consola.
* Informe técnico en `docs/informe-SPEC-005.html` y `.md`.
