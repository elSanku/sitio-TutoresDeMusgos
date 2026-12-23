# Plan Técnico - SPEC-009: Coherencia de Marca, Optimización Técnica y Preparación de Deploy

## 1. Responsabilidades por capa (`AGENTS.md`)

### 1.1 `src/Tutores.Domain` (C# puro, cero dependencias a Blazor/JS/Red)
- **`Configuration/SiteConfig.cs`:**
  - Declarar constantes canónicas `DefaultBrandName = "El Wn de los Tutores"`, `DefaultWhatsAppNumber = "56900000000"`, `DefaultInstagramHandle = "@elwndelostutores"`, `DefaultInstagramUser = "elwndelostutores"` y `DefaultSiteBaseUrl = "https://elwndelostutores.cl"`.
  - Usar dichas constantes como valores iniciales de las propiedades de `SiteConfig` y como fallback en `GetInstagramUrl()`.
- **`Checkout/WhatsAppQuoteBuilder.cs` y `Checkout/WhatsAppContactBuilder.cs`:**
  - Reemplazar el literal fallback `"Musgo Vivo"` por `SiteConfig.DefaultBrandName`.
- **`Checkout/PhoneValidator.cs` (interno, Ponytail) + `CheckoutForm.cs` + `ContactForm.cs`:**
  - Extraer la validación común de caracteres permitidos (`+`, espacio, `-`, `(`, `)`) y conteo de dígitos (`8`..`15`, largo máximo `30`) en `PhoneValidator.Validate(string phone, string emptyMessage)` dentro de `Tutores.Domain.Checkout`, consumido por `CheckoutForm` y `ContactForm` sin duplicar bucles y manteniendo mensajes claros en español que incluyan `"teléfono"` y `"8"`/`"15"` dígitos.
- **`Seo/SeoStructuredDataBuilder.cs`:**
  - Reemplazar literales `"El Weon de los Tutores"` y `"https://elweondelostutores.cl"` por `SiteConfig.DefaultBrandName` y `SiteConfig.DefaultSiteBaseUrl`.
  - Incorporar un helper `SerializeSafeJsonLd<T>(T payload)` que serialice con `JsonOptions` y reemplace `"</"` por `"<\\/"` (`StringComparison.Ordinal`) para blindar la inyección con `MarkupString` dentro de `<script type="application/ld+json">`.

### 1.2 `src/Tutores.Web` (Blazor WebAssembly Standalone + CSS nativo + JS ES Modules)
- **Configuración y activos SEO estáticos (`wwwroot/`):**
  - `appsettings.json`, `robots.txt`, `sitemap.xml`: actualizar a `El Wn de los Tutores`, `@elwndelostutores` y `https://elwndelostutores.cl`.
  - `index.html`: conservar `<title>El Wn de los Tutores | Tutores de Musgo Sphagnum en Santiago</title>` (reemplazado dinámicamente por `<PageTitle>`) y metadatos globales (`og:type`, `og:site_name`, `og:image`, `og:image:width`, `og:image:height`, `og:image:alt` sin *em dash*, `og:locale`, `twitter:card`, `twitter:image`), retirando `<meta name="description">`, `<link rel="canonical">`, `og:title`, `og:description`, `og:url`, `twitter:title` y `twitter:description` estáticos para evitar duplicados con `HeadOutlet`. Subir cache-busting a `css/app.css?v=9`.
  - `Components/Home/AnatomyComparisonSection.razor`: inyectar `@inject SiteConfig Config` y reemplazar las 7 referencias fijas a `"Musgo Vivo"` por `@Config.BrandName`.
- **Infraestructura JSInterop unificada (`Infrastructure/CartJsInterop.cs` + `wwwroot/js/cartInterop.js`):**
  - En `cartInterop.js`: usar `CART_STORAGE_KEY = 'el_wn_tutores_cart_v1'` con lectura de respaldo `LEGACY_CART_STORAGE_KEY = 'musgo_vivo_cart_v1'` en `getCart()` para no perder carritos previos.
  - Crear `CartJsInterop` (`Scoped`, `IAsyncDisposable`) encapsulando la carga perezosa única de `./js/cartInterop.js` y exponiendo métodos tipados (`GetCartJsonAsync`, `SetCartJsonAsync`, `OpenWhatsAppAsync`, `ScrollToProductAsync`, `IsDesktopAsync`, `FocusCartPanelAsync`, `SetBodyScrollLockedAsync`, `ActivateDrawerFocusAsync`, `DeactivateDrawerFocusAsync`) con manejo seguro de `JSException` / `JSDisconnectedException`.
  - Registrar `builder.Services.AddScoped<CartJsInterop>()` en `Program.cs` y refactorizar `LocalStorageCartAdapter`, `WhatsAppCheckoutGateway`, `Productos.razor` y `CartPanel.razor` para inyectar `CartJsInterop`.
- **Accesibilidad en formularios y tope en recomendador:**
  - `Components/Catalog/CartPanel.razor`: agregar `aria-required="true"` y `@ref` en `checkout-name`, `checkout-commune`, `checkout-custom-commune` y `checkout-phone`, e invocar `FocusFirstInvalidFieldAsync()` cuando `!validation.IsValid`.
  - `Components/Home/TutorRecommenderSection.razor`: consultar cantidad existente en `CartState.Cart.Items` antes de `AddItemAsync` y mostrar mensaje explícito si ya estaba en `Cart.MaxQuantityPerItem`.
- **Header sticky global y scroll entre rutas (`wwwroot/js/scrollEffects.js`, `MainLayout.razor`, `Home.razor`):**
  - En `scrollEffects.js`: separar `initHeaderScroll()` / `disposeHeaderScroll()` + `resetWindowScroll()` (que gestionan `.site-header.is-scrolled` en cualquier página y limpian la clase al liberar) de `observeRevealElements()` / `disposeRevealObserver()` (que gestionan `--scroll-progress`, `--hero-parallax`, `--anatomy-parallax` y `[data-reveal]` exclusivamente en `Home.razor`, limpiando variables CSS al desmontar).
  - En `MainLayout.razor`: implementar `IAsyncDisposable`, inicializar `initHeaderScroll()` en `OnAfterRenderAsync(firstRender)` y suscribirse a `Navigation.LocationChanged` para invocar `resetWindowScroll()` cuando cambie la ruta base sin `#` ni `?destacado=`.
  - En `Home.razor`: invocar `observeRevealElements()` solo en `firstRender` y una única vez tras finalizar la carga de productos (`_catalogRevealSynced`), evitando recrear el `IntersectionObserver` en cada render.
- **Deploy e higiene (`netlify.toml`, `wwwroot/css/app.css`, `README.md`, `specs/001-ejemplo-base/`):**
  - `netlify.toml`: comando de build Linux que limpia `dist`, instala `.NET 10` con `dotnet-install.sh` si `dotnet --list-sdks` no incluye `10.`, ejecuta `dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist`, y bloque `[[headers]]` con `X-Content-Type-Options`, `Referrer-Policy` y `X-Frame-Options`.
  - `wwwroot/css/app.css`: reparar comentarios con mojibake UTF-8 y eliminar `.spec-placeholder`, `.spec-label`, `.spec-lead` preservando todas las marcas `SPEC-001`..`SPEC-008`.
  - Eliminar `specs/001-ejemplo-base/` y actualizar `README.md`.

### 1.3 `tests/Tutores.Domain.Tests` (xUnit)
- Actualizar expectativas de marca por defecto en `ContactFormTests.cs` y `SeoStructuredDataBuilderTests.cs`.
- Agregar prueba unitaria en `SeoStructuredDataBuilderTests.cs` verificando que un producto con `</script>` en `ShortDescription` produce `<\/script>` en el JSON-LD sin romper el parseo `JsonDocument.Parse`.

## 2. Estrategia de verificación
1. `dotnet build` (`0` errores, `0` advertencias).
2. `dotnet test` (toda la suite xUnit en verde).
3. `Remove-Item dist -Recurse -Force -ErrorAction SilentlyContinue; dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist`.
4. Validación QA integral con subagente `reviewer`.
