# Plan Técnico — SPEC-004: Contacto (`/contacto`), Netlify Forms, 404 y Validación Final V1

## 1. Arquitectura y Responsabilidades por Capa (según `AGENTS.md`)

1. **`src/Tutores.Domain` (Extensión pura — cero dependencias Blazor/red):**
   * `Checkout/ContactForm.cs`: Record + `Normalize()` + `Validate()` con reglas estrictas en español:
     * `Name` (obligatorio, máx. `100`), `Email` (formato `usuario@dominio.tld` con punto válido, máx. `150`), `Phone` (solo `+`, espacios, guiones, paréntesis y dígitos; entre `8` y `15` dígitos, máx. `30`), `Subject` (valores cerrados `ContactSubjects`: `"Consulta general"`, `"Pedido especial"`, `"Compra mayorista viveros"`), `Message` (obligatorio, máx. `1000`), `BotField` (honeypot opcional).
   * `Checkout/WhatsAppContactBuilder.cs` (o método en `WhatsAppQuoteBuilder`): Construye enlace de respaldo `https://wa.me/<digitos>?text=<Uri.EscapeDataString(...)>` con marca `P1`, motivo, nombre, email, teléfono y mensaje.
   * `Configuration/SiteConfig.cs`: Helper puro `GetInstagramUrl()` normalizando `InstagramHandle` (`@musgovivo.cl` -> `https://www.instagram.com/musgovivo.cl/`).

2. **`src/Tutores.Web` (Activos, Infraestructura desacoplada y UI):**
   * **Activos WebP (`wwwroot/images/`):**
     * Generar con `image-generator` y convertir a `.webp` con `ffmpeg`:
       * `wwwroot/images/tutor-triste-404.webp` (tutor de musgo con ojos tristes para 404)
       * `wwwroot/images/tutor-feliz-exito.webp` (tutor de musgo feliz para confirmación de `/contacto`, sobre el cual superponemos hojitas SVG/CSS animadas que brotan al confirmar, respetando `@media (prefers-reduced-motion: reduce)`).
   * **`wwwroot/index.html`:**
     * `<base href="/" />` ya garantiza que rutas multinivel (`/a/b/c`) resuelvan `images/...` correctamente.
     * Agregar `<form name="contacto" data-netlify="true" netlify-honeypot="bot-field" hidden>` con `<input type="hidden" name="form-name" value="contacto" />`, `bot-field`, `nombre`, `email`, `telefono`, `motivo` y `mensaje` (`CA-04`).
   * **Infraestructura (`Infrastructure/IContactGateway.cs` & `NetlifyContactGateway.cs`):**
     * Envía `POST "/"` con `FormUrlEncodedContent` (`form-name=contacto`, `nombre`, `email`, `telefono`, `motivo`, `mensaje`).
     * **Detección anti-falso-positivo local/SPA:** Verifica si la respuesta no es `2xx`, o si la URL base es `localhost`/`127.0.0.1` cuando el contenido devuelto corresponde al HTML de la propia SPA (`<div id="app">`) en lugar de una respuesta procesada por Netlify Forms; en ambos casos devuelve `ContactSubmitResult.Failure(...)` para activar el aviso amigable + respaldo WhatsApp (`RF-4`).
     * Registrado en `Program.cs` (`Scoped`).
   * **Vistas (`Pages/Contacto.razor` y `Pages/NotFound.razor`):**
     * `Contacto.razor` (`@page "/contacto"`): Formulario accesible con estados `Listo` / `Enviando` / `Exitoso` (tutor feliz + brotes SVG animados CSS + botón `"Enviar otra consulta"` + enlaces `/` y `/productos`) / `Error` (conserva datos, `"Reintentar"` + botón respaldo WhatsApp). Columna lateral con botón directo WhatsApp (`P2`), Instagram (`P3`, `target="_blank" rel="noopener noreferrer"`) y cobertura Gran Santiago.
     * `NotFound.razor` (`@page "/not-found"` + usado por `Routes`/`Router` `<NotFound>`): Mantiene `MainLayout`, muestra `images/tutor-triste-404.webp`, título `"No fue posible establecer raíces aquí"` y botón `"Volver al inicio"` (`href="/"`).
   * **Estilos (`wwwroot/css/app.css`):** Bloque `/* INI SPEC-004 */` / `/* FIN SPEC-004 */` preservando `SPEC-001`–`SPEC-003`, con `@keyframes leaf-sprout` bajo `@media (prefers-reduced-motion: no-preference)`.

## 2. Estrategia de Verificación
* `dotnet build --no-restore` (`0` errores, `0` advertencias).
* `dotnet test --no-restore --no-build` (pruebas previas + nuevas pruebas de `ContactForm`, `WhatsAppContactBuilder`, `SiteConfig.GetInstagramUrl`).
* `dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist`.
* Validación Final V1 en vivo con `chrome-devtools` (`360px` y `1280px`) sobre `/`, `/productos`, `/contacto` (validación + simulación local hacia respaldo WhatsApp) y `/ruta/no/existe` (404).
