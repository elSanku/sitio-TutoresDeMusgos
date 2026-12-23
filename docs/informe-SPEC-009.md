# Informe Técnico - SPEC-009: Coherencia de Marca, Optimización Técnica y Preparación de Deploy

> **Propósito:** Documento didáctico de cierre pensado para desarrolladores junior y semi-senior que explica **qué** incoherencias se detectaron tras auditar el proyecto completo, **por qué** ocurrían a nivel de arquitectura en Blazor WebAssembly y **cómo** se resolvieron aplicando disciplina SDD y Ponytail.

* **Spec de referencia:** `specs/009-coherencia-y-optimizacion/spec.md`
* **Estado:** Implementada y validada (`123/123` pruebas xUnit en verde, `0` advertencias)
* **Reglas SSOT cubiertas:** `RN-02`, `RN-03`, `RN-04`, `RN-05`, `RN-06`, `CA-01`, `CA-02`, `CA-03`, `CA-04`

---

## 1. Resumen Ejecutivo (Qué Problema Resuelve)

Al crecer un proyecto por fases (`SPEC-001` a `SPEC-008`), suelen aparecer pequeñas fisuras entre capas: nombres de marca antiguos mezclados con los nuevos, etiquetas SEO que se duplican al navegar en una SPA, servicios JavaScript importados varias veces y scripts de scroll que dejan estado residual al cambiar de página. `SPEC-009` audita y consolida toda la solución para dejarla uniforme bajo la marca oficial **El Wn de los Tutores** (`https://elwndelostutores.cl`, `@elwndelostutores`) y lista para desplegarse sin fricción en Netlify.

## 2. Mapa de Componentes y Archivos Modificados

| Capa / Módulo | Archivo | Responsabilidad |
| :--- | :--- | :--- |
| Dominio (`Tutores.Domain`) | `Configuration/SiteConfig.cs`, `Checkout/WhatsAppQuoteBuilder.cs`, `Checkout/WhatsAppContactBuilder.cs` | Constantes canónicas de marca (`El Wn de los Tutores`, `@elwndelostutores`, `https://elwndelostutores.cl`) como única fuente de respaldo. |
| Dominio (`Tutores.Domain`) | `Checkout/PhoneValidator.cs`, `Checkout/CheckoutForm.cs`, `Checkout/ContactForm.cs` | Validador telefónico compartido (`8` a `15` dígitos, caracteres permitidos) sin duplicar lógica entre formularios. |
| Dominio (`Tutores.Domain`) | `Seo/SeoStructuredDataBuilder.cs` | Escape seguro de `</` como `<\/` al serializar JSON-LD (`Store`, `ItemList`, `FAQPage`). |
| Infraestructura (`Tutores.Web`) | `Infrastructure/CartJsInterop.cs`, `wwwroot/js/cartInterop.js`, `Program.cs` | Servicio `Scoped` único que encapsula `./js/cartInterop.js` con lectura retrocompatible de `localStorage`. |
| Presentación (`Tutores.Web`) | `wwwroot/index.html`, `wwwroot/appsettings.json`, `wwwroot/robots.txt`, `wwwroot/sitemap.xml`, `Components/Home/AnatomyComparisonSection.razor` | Metadatos base sin duplicar `canonical`/`description` con `HeadOutlet`, eliminación de *em dash* y marca dinámica `@Config.BrandName` en tabla comparativa. |
| Presentación (`Tutores.Web`) | `Layout/MainLayout.razor`, `Pages/Home.razor`, `wwwroot/js/scrollEffects.js`, `Components/Catalog/CartPanel.razor`, `Components/Home/TutorRecommenderSection.razor` | Header sticky global con reset de scroll entre rutas, foco accesible al primer error en checkout y aviso de tope de `99` unidades en recomendador. |
| Deploy y Estilos | `netlify.toml`, `wwwroot/css/app.css`, `README.md` | Instalación automática de `.NET 10 SDK` en Linux + cabeceras de seguridad, corrección de mojibake UTF-8 y limpieza de CSS/plantilla residual. |
| Pruebas (`Tutores.Domain.Tests`) | `ContactFormTests.cs`, `SeoStructuredDataBuilderTests.cs` | Cobertura determinista de los nuevos defaults de marca y escape de `</script>` en JSON-LD (`123` pruebas en total). |

## 3. Decisiones Técnicas Clave (El "Por Qué" para Entrevistas o Revisiones)

* **¿Por qué quitamos `<link rel="canonical">` y `<meta name="description">` de `index.html`?**
  En Blazor WebAssembly, `HeadOutlet` se monta con el selector `"head::after"`: eso significa que **agrega** las etiquetas de `<HeadContent>` al final de `<head>`, pero **no borra** etiquetas estáticas previas de `index.html` (a diferencia de `<title>`, que sí reemplaza). Tener `canonical` en ambos lugares provocaba dos `<link rel="canonical">` contradictorios al visitar `/productos` o `/contacto`, haciendo que Google descarte ambos. Dejar en `index.html` solo los metadatos globales invariantes (`og:image`, `og:site_name`, iconos) garantiza un único `canonical` limpio por ruta.
* **¿Por qué centralizamos `./js/cartInterop.js` en `CartJsInterop` (`Scoped`)?**
  Antes, cuatro clases/componentes (`LocalStorageCartAdapter`, `WhatsAppCheckoutGateway`, `Productos.razor` y `CartPanel.razor`) mantenían su propio `IJSObjectReference? _module` y su propio bloque `DisposeAsync()`. En Blazor WASM, un servicio `Scoped` vive durante toda la sesión de la pestaña: encapsular allí la importación perezosa reduce código repetido (`try/catch/DisposeAsync`) y mantiene la separación limpia entre UI e interoperabilidad JS.
* **¿Por qué movimos el listener `.is-scrolled` del header a `MainLayout.razor`?**
  El `<header class="site-header">` vive en `MainLayout`, no dentro de `Home.razor`. Cuando el listener de scroll solo existía en `Home.razor`, navegar desde el Home scrolleado hacia `/contacto` dejaba la clase `.is-scrolled` pegada aunque el usuario subiera al inicio, y en `/productos` nunca se activaba. Al gestionarlo en `MainLayout` junto con `Navigation.LocationChanged`, el header responde igual en todas las vistas y restablece el scroll al tope al cambiar de sección (respetando enlaces con `#` o `?destacado=`).
* **¿Por qué `netlify.toml` instala `.NET 10` con `dotnet-install.sh`?**
  Las imágenes base de build en Netlify Linux no siempre incluyen la última versión mayor de `.NET` recién lanzada. Verificar `dotnet --list-sdks | grep -q '^10\.'` e instalar el canal `10.0` bajo `$HOME/.dotnet` solo cuando falta hace que el despliegue continuo funcione de inmediato sin depender de actualizaciones manuales en la imagen de Netlify.

## 4. Seguridad, Privacidad y Casos Borde Cubiertos

* **Blindaje XSS en JSON-LD (`</script>`):** `JavaScriptEncoder.UnsafeRelaxedJsonEscaping` evita escapar vocales con tilde (`á`, `é`, `ñ`) para mantener el JSON legible, pero tampoco escapa `<` ni `>`. Como el JSON-LD se inyecta con `MarkupString` dentro de `<script type="application/ld+json">`, reemplazar `</` por `<\/` (válido según la especificación JSON RFC 8259) impide que cualquier texto futuro en `products.json` cierre prematuramente la etiqueta `<script>`.
* **Cabeceras HTTP de seguridad en Netlify:** Se configuraron `X-Content-Type-Options: nosniff`, `Referrer-Policy: strict-origin-when-cross-origin` y `X-Frame-Options: DENY` para todas las rutas estáticas.
* **Retrocompatibilidad de `localStorage` y tope de 99 unidades:** `cartInterop.js` escribe en `el_wn_tutores_cart_v1` pero lee como respaldo `musgo_vivo_cart_v1` para no vaciar carritos previos; además, `TutorRecommenderSection` informa explícitamente cuando un ítem ya alcanzó las `99` unidades máximas.

## 5. Cómo Verificar y Probar Esta Entrega

1. **Compilación completa:** `dotnet build` (`0` errores, `0` advertencias).
2. **Suite unitaria xUnit:** `dotnet test` (`123/123` pruebas en verde).
3. **Publicación estática tipo Netlify:** `dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist`
4. **Prueba manual rápida:**
   - Ejecutar `dotnet run --project src/Tutores.Web/Tutores.Web.csproj`.
   - Hacer scroll en `/`, pulsar `Contacto` en el header sticky y comprobar que `/contacto` abre arriba del todo con el header limpio y vuelve a activar el efecto translúcido al hacer scroll.
   - Inspeccionar `<head>` en DevTools sobre `/productos` y confirmar que existe un único `<link rel="canonical" href="https://elwndelostutores.cl/productos">`.
