# Informe Técnico — SPEC-004: Contacto (`/contacto`), Netlify Forms, 404 y Guía de Arquitectura V1

> **Propósito:** Documento didáctico de cierre para desarrolladores junior o semi senior que explica **qué** se construyó en `SPEC-004` y **qué revisar en el código** para defender cada decisión técnica de la Versión 1.0.

* **Spec de referencia:** `specs/004-contacto-netlify-forms/spec.md`
* **Estado:** Implementada y validada (V1 completa)
* **Reglas SSOT cubiertas:** `RN-05`, `CA-04`, `P1`, `P2`, `P3`, `CA-13`–`CA-15`

---

## 1. Resumen Ejecutivo (Qué Problema Resuelve)
Cierra el flujo V1 agregando la vista `/contacto` integrada con **Netlify Forms** (con respaldo automático a WhatsApp si falla o se prueba localmente), los canales directos de atención (WhatsApp, Instagram, cobertura en Santiago) y la página 404 personalizada con el tutor de musgo triste.

---

## 2. Mapa de Componentes y Archivos Creados / Editados

| Capa / Módulo | Archivo | Responsabilidad |
| :--- | :--- | :--- |
| **Dominio** | `src/Tutores.Domain/Checkout/ContactForm.cs`, `WhatsAppContactBuilder.cs`, `Configuration/SiteConfig.cs` | Validación estricta de email, teléfono (`8..15` dígitos), motivo cerrado, longitudes máximas, URL Instagram normalizada y mensaje respaldo WhatsApp. |
| **HTML Estático** | `src/Tutores.Web/wwwroot/index.html` | Formulario oculto `name="contacto"` con `data-netlify="true"`, `netlify-honeypot="bot-field"` y `form-name` para que Netlify lo detecte en build. |
| **Infraestructura** | `src/Tutores.Web/Infrastructure/IContactGateway.cs`, `NetlifyContactGateway.cs`, `Program.cs` | Envía `FormUrlEncodedContent` a `/`, bloquea spam en silencio y detecta entorno local o respuesta SPA HTML para evitar falsos positivos. |
| **Presentación** | `src/Tutores.Web/Pages/Contacto.razor`, `NotFound.razor`, `wwwroot/css/app.css`, `wwwroot/images/tutor-*.webp` | Formulario con estados `Listo / Enviando / Éxito (tutor feliz + brotes SVG CSS) / Error (respaldo WhatsApp)` y página 404 con tutor triste. |
| **Pruebas (xUnit)** | `tests/Tutores.Domain.Tests/ContactFormTests.cs` | 37 pruebas nuevas (`103/103` totales en verde). |

---

## 3. Qué Revisar en el Código y Por Qué Elegimos Estas Opciones (Guía para Entrevistas)

1. **¿Por qué `Tutores.Domain` no tiene referencias a Blazor, JS ni HTTP?**
   * **Revisa:** `src/Tutores.Domain/Tutores.Domain.csproj`.
   * **Por qué:** Permite correr 103 pruebas xUnit en ~150 ms sin levantar navegador y reutilizar exactamente las mismas entidades, cálculos CLP y validaciones en V2 cuando agregues `Tutores.Api` (ASP.NET Core Minimal API + Dapper + SQL Server).
2. **¿Por qué un formulario oculto en `index.html` además de `Contacto.razor`?**
   * **Revisa:** `src/Tutores.Web/wwwroot/index.html` y `src/Tutores.Web/Infrastructure/NetlifyContactGateway.cs`.
   * **Por qué:** Blazor WebAssembly genera el DOM en el navegador; el bot de Netlify escanea solo HTML estático al compilar. El `<form hidden>` registra el esquema en Netlify y `NetlifyContactGateway` envía los datos por `HttpClient` detectando respuestas SPA (`id="app"`) o `localhost` para no mostrar éxito falso.
3. **¿Por qué interfaces `ICartStorage`, `ICheckoutGateway` e `IContactGateway`?**
   * **Revisa:** `src/Tutores.Web/Infrastructure/` y `Program.cs`.
   * **Por qué:** Aísla los detalles de V1 (`localStorage`, WhatsApp, Netlify Forms). En V2 cambias la implementación en `Program.cs` por llamadas a tu API sin reescribir `Productos.razor` ni `Contacto.razor`.
4. **¿Por qué `ClpFormatter` fija su propio `NumberFormatInfo`?**
   * **Revisa:** `src/Tutores.Domain/Formatting/ClpFormatter.cs`.
   * **Por qué:** En WASM la cultura depende del navegador del visitante; fijar separador `.` y `0` decimales evita errores de formato en celulares configurados en inglés.
5. **¿Por qué `Base href="/"` y estilos nativos con `DESIGN.md` en vez de Bootstrap?**
   * **Revisa:** `wwwroot/index.html`, `NotFound.razor` y `wwwroot/css/app.css`.
   * **Por qué:** `<base href="/">` asegura que `images/tutor-triste-404.webp` cargue incluso en `/ruta/multinivel/404`. Evitar Bootstrap elimina peso innecesario y da identidad visual propia.

---

## 4. Cómo Verificar la V1 Completa
1. `dotnet build --no-restore` (`0` errores, `0` advertencias).
2. `dotnet test --no-restore --no-build` (`103/103` pruebas xUnit en verde).
3. `dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist`.
4. Probar `/`, `/productos`, `/contacto` y `/ruta/no/existe` en navegador.
