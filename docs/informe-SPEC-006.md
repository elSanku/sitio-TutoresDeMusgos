# Informe Técnico — SPEC-006: Correcciones Técnicas, Consolidación y Pulido Visual

> **Propósito:** Documento didáctico que resume las correcciones de accesibilidad, bugs de estado, consolidación de dominio/configuración y mejoras visuales aplicadas tras la auditoría del proyecto.

* **Spec de referencia:** `specs/006-correcciones-y-pulido/spec.md`
* **Estado:** Implementada y validada (`108/108` pruebas xUnit en verde)

---

## 1. Qué se corrigió y mejoró
1. **Legibilidad del Hero y Guía de Uso (`app.css`, `CareGuideSection.razor`, `scrollEffects.js`):**
   - Se restauró el degradado lateral izquierdo (`90deg`) en `.hero-media::after` para proteger el contraste del titular `<h1>` superpuesto en escritorio y se eliminó `border-color` huérfano.
   - Se reemplazó el efecto *scroll-driven* de `background-clip: text` al 20% de opacidad en `CareGuideSection` por una revelación accesible por paso (`data-reveal`), garantizando contraste WCAG AA en todo momento.
   - Se retiró el parámetro sin uso `ProductVideoPath` (disciplina Ponytail) y las reglas CSS muertas asociadas.
2. **Diagrama Anatómico interactivo bidireccional (`AnatomyComparisonSection.razor`):**
   - Las tres zonas del SVG (`01 Apilable`, `02 Sphagnum`, `03 Anclaje`) ahora usan `.anatomy-zone-group` e `.is-dimmed` con soporte de puntero y teclado (`tabindex="0"`, `role="button"`, `Enter`/`Space`), sincronizadas bidireccionalmente con la tabla comparativa.
3. **Bugs de estado e interacción (`MainLayout.razor`, `Productos.razor`, `ProductCard.razor`):**
   - `MainLayout.HandleCartChanged` ahora cancela pulsos previos con `CancellationTokenSource` ante clics rápidos consecutivos.
   - `Productos.razor` aplica `.is-pulsing` también sobre `.mobile-cart-bar`.
   - `ProductCard.HandleQuantityChange` resincroniza el `<input>` del DOM con `@key="_inputSyncVersion"` cuando el usuario ingresa texto no numérico.
4. **Consolidación de dominio y configuración (`Tutores.Domain` + `Tutores.Web`):**
   - `WhatsAppQuoteBuilder` reutiliza `SiteConfig.ExtractDigits` eliminando la copia privada duplicada.
   - `CheckoutForm` incorpora `CheckoutValidationResult` (`ValidateFields()`), límites máximos (`MaxCustomerNameLength`, `MaxCommuneLength`, `MaxPhoneLength`, `MaxPhoneDigits`, `MaxNotesLength`) y validación de caracteres permitidos en teléfono alineada con `ContactForm`.
   - `CartPanel.razor` delega la validación a `CheckoutForm.ValidateFields()` sin `CountDigits` duplicado.
   - `SiteConfig` se lee desde `wwwroot/appsettings.json` (con fallback seguro) y se inyecta por DI en `Program.cs`, eliminando los `new SiteConfig()` locales en `MainLayout`, `CartPanel` y `Contacto`.
5. **Footer enriquecido (`MainLayout.razor` & `app.css`):**
   - Se añadieron accesos directos a WhatsApp e Instagram junto a cobertura de despacho en el Gran Santiago y horario referencial.

---

## 2. Verificación ejecutada
* `dotnet build --no-restore`: **0 advertencias, 0 errores**.
* `dotnet test --no-build`: **108/108 pruebas xUnit en verde** (incluyendo los 5 casos nuevos en `CheckoutFormTests`).
