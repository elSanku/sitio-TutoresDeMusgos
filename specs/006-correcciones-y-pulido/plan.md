# Plan Técnico — SPEC-006: Correcciones Técnicas, Consolidación y Pulido Visual

## 1. Arquitectura y responsabilidades por capa
* **`Tutores.Domain` (Dominio puro, sin dependencias externas):**
  - `SiteConfig`: Mantener `ExtractDigits` como helper único (`public static` para uso directo desde `WhatsAppQuoteBuilder` y otros consumidores).
  - `WhatsAppQuoteBuilder`: Eliminar `ExtractDigits` privado y delegar en `SiteConfig.ExtractDigits`.
  - `CheckoutForm`: Alinear límites y reglas con `ContactForm` (`MaxCustomerNameLength = 100`, `MaxPhoneLength = 30`, `MaxPhoneDigits = 15`, `MaxNotesLength = 300`, validación de caracteres permitidos en teléfono `+`, espacio, `-`, `(`, `)`) y exponer `ValidateFields()` (o `CheckoutValidationResult`) reutilizable desde `CartPanel.razor` sin duplicar lógica.
* **`Tutores.Web` (UI Blazor WASM Standalone + CSS nativo):**
  - `wwwroot/appsettings.json` + `Program.cs`: Cargar sección `SiteConfig` desde `builder.Configuration` (con fallback a `new SiteConfig()`) y registrarla como singleton en DI.
  - `MainLayout.razor`: Inyectar `SiteConfig`, reemplazar `async void HandleCartChanged` con cancelación vía `CancellationTokenSource` para el pulso de `450ms`, y enriquecer el `<footer>` con enlaces a WhatsApp, Instagram, cobertura en Gran Santiago y horario referencial.
  - `Productos.razor`: Aplicar clase `is-pulsing` en `.mobile-cart-bar` cuando `CartState.TotalUnits` aumente (con cancelación segura).
  - `ProductCard.razor`: Usar `@bind-value` o forzar la resincronización del `<input>` numérico cuando el texto ingresado no sea un entero válido.
  - `CartPanel.razor`: Inyectar `SiteConfig` y delegar la validación del formulario a `CheckoutForm` (`ValidateFields()`), eliminando `CountDigits` duplicado.
  - `AnatomyComparisonSection.razor`: Envolver las tres zonas del SVG (`01`, `02`, `03`) en `<g class="anatomy-zone-group ...">` con `tabindex="0"`, `role="button"`, `aria-pressed`, `@onmouseenter`, `@onmouseleave`, `@onclick` y `@onkeydown` (`Enter`/`Space`), aplicando `.is-dimmed` a las zonas inactivas cuando `_activeZone` tenga valor.
  - `CareGuideSection.razor` + `scrollEffects.js`: Retirar `ProductVideoPath` / `ProductVideoPosterPath` y el cálculo de `--care-progress` si no se utiliza; usar `data-reveal` en los pasos `01` y `02`.
  - `wwwroot/css/app.css`: Consolidar reglas de `SPEC-006` restaurando el degradado lateral izquierdo en `.hero-media::after`, eliminando `border-color` huérfano, retirando el `background-clip: text` de `.care-section`, estandarizando estilos de `.anatomy-zone-group` y el nuevo `.site-footer`, preservando marcas `SPEC-001`–`SPEC-005`.
* **`Tutores.Domain.Tests` (xUnit):**
  - Ampliar `WhatsAppQuoteBuilderTests.cs` / crear `CheckoutFormTests.cs` cubriendo límites máximos, caracteres inválidos en teléfono, máximo de dígitos y `CheckoutValidationResult`.

## 2. Estrategia de verificación
* Compilación: `dotnet build`
* Pruebas unitarias: `dotnet test`
* Publicación estática: `dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist`
