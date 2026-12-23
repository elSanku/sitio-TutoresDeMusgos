# Tareas — SPEC-006: Correcciones Técnicas, Consolidación y Pulido Visual

- [x] **T1. Consolidar `SiteConfig.ExtractDigits`, `WhatsAppQuoteBuilder` y validación estructurada en `CheckoutForm` + tests xUnit.** RF-4 (`RN-03`, `RN-04`)
  - Hecho cuando: `WhatsAppQuoteBuilder` reutilice `SiteConfig.ExtractDigits`, `CheckoutForm` valide límites máximos y caracteres permitidos alineados con `ContactForm`, y `CheckoutFormTests` pase con `dotnet test`.
- [x] **T2. Centralizar `SiteConfig` en `wwwroot/appsettings.json` + DI en `Program.cs`.** RF-4 (`RN-05`)
  - Hecho cuando: `Program.cs` registre `SiteConfig` desde configuración con fallback y `MainLayout.razor`, `CartPanel.razor` y `Contacto.razor` lo reciban por `@inject`.
- [x] **T3. Delegar validación en `CartPanel.razor` y corregir desincronización de input en `ProductCard.razor`.** RF-3, RF-4 (`RN-03`, `RN-04`)
  - Hecho cuando: `CartPanel.razor` use `CheckoutForm.ValidateFields()` sin `CountDigits` local, y `ProductCard.razor` restaure el `<input>` ante entradas no numéricas.
- [x] **T4. Corregir pulso del carrito en `MainLayout.razor` / `Productos.razor` y enriquecer `<footer>`.** RF-3, RF-5 (`RN-05`, `RN-06`)
  - Hecho cuando: `MainLayout` cancele pulsos previos con `CancellationTokenSource`, `Productos.razor` aplique `is-pulsing` en `.mobile-cart-bar` y el `<footer>` muestre WhatsApp, Instagram, cobertura y horario.
- [x] **T5. Hacer interactivo el SVG de `AnatomyComparisonSection.razor` y limpiar `CareGuideSection.razor` / `scrollEffects.js`.** RF-1, RF-2 (`RN-02`, `RN-06`)
  - Hecho cuando: Las 3 zonas del SVG respondan a puntero y teclado sincronizadas con la tabla usando `.anatomy-zone-group` e `.is-dimmed`, y `CareGuideSection` retire `ProductVideoPath` usando `data-reveal`.
- [x] **T6. Consolidar `app.css`, verificar `dotnet build` / `dotnet test`, actualizar `MEMORY.md` y generar informe `SPEC-006`.** RF-1, RF-5 (`RN-06`)
  - Hecho cuando: `.hero-media::after` recupere el degradado izquierdo, se elimine `background-clip: text` de `.care-section`, `app.css` quede limpio sin romper marcas previas, `dotnet build` y `dotnet test` pasen en verde, y existan `MEMORY.md` y `docs/informe-SPEC-006.{md,html}`.
