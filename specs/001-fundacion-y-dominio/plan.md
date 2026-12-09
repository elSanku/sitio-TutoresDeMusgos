# Plan Técnico — SPEC-001: Fundación, Dominio y Catálogo Base

## 1. Arquitectura y Responsabilidades por Capa (según `AGENTS.md`)

1. **`src/Tutores.Domain` (Class Library `.NET 10` — cero dependencias externas):**
   * `Entities/Product.cs`: `Product` (`record`), `ProductCategory` (`Tutor`, `Pack`) y validador `CatalogValidator` (`RN-01`, `CL-01`).
   * `Formatting/ClpFormatter.cs`: Formateo determinista de enteros CLP usando `CultureInfo` chileno invariante (`$0`, `$8.990`, `$1.234.567`) (`RN-02`, `CL-03`).
   * `Entities/Cart.cs`: `CartItem`, `Cart` (operaciones puras: `AddItem`, `UpdateQuantity`, `RemoveItem`, `Clear`, `Sanitize`, `CalculateTotalClp`, límite máximo `99` unidades/ítem) (`RN-03`, `TR-01`, `CL-02`).
   * `Checkout/CheckoutForm.cs` & `WhatsAppQuoteBuilder.cs`: Validación de `Nombre`, `Comuna`, `Teléfono` (`>= 8` dígitos), `Notas` opcional, construcción del mensaje estructurado con subtotales por ítem y URL `https://wa.me/...` usando `Uri.EscapeDataString` (`RN-04`, `TR-02`, `CA-02`, `CA-03`).
   * `Configuration/SiteConfig.cs`: Configuración pública (`BrandName`, `WhatsAppNumber`, `InstagramHandle`, `SiteBaseUrl`) con valores por defecto `P1`–`P3`.

2. **`src/Tutores.Web` (Blazor WebAssembly Standalone `.NET 10` — plantilla limpia sin Bootstrap):**
   * `wwwroot/data/products.json`: Catálogo inicial con Tutor 50 cm, Tutor 70 cm, Tutor 100 cm, Pack x2 (70 cm) y Pack x3 Mix (`P4`).
   * `wwwroot/index.html`: `lang="es"`, fuentes Google (`Fraunces` y `DM Sans`), metadatos SEO/OpenGraph con `SiteBaseUrl` configurable.
   * `wwwroot/css/app.css`: Variables `:root` de `DESIGN.md`, tipografía base, resets ligeros, botones `>= 44px`, layout del header/nav y footer mínimo.
   * `Layout/MainLayout.razor`: Landmarks semánticos (`header`, `nav`, `main`, `footer`), navegación separada (`Inicio`, `Productos`, `Contacto`) y botón `Cotizar (0)` en terracota apuntando a `/productos`.
   * `Pages/Home.razor`, `Pages/Productos.razor`, `Pages/Contacto.razor`: Vistas base navegables (marcadores limpios sin 404 listos para `SPEC-002`..`SPEC-004`).
   * `netlify.toml` (en raíz del repo): Comando `dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist`, directorio `dist/wwwroot` y redirect SPA `/* -> /index.html 200`.

3. **`tests/Tutores.Domain.Tests` (xUnit `.NET 10`):**
   * Pruebas unitarias deterministas nombradas con trazabilidad `RNxx_...` / `CAxx_...` cubriendo catálogo, CLP, carrito y checkout WhatsApp.

## 2. Seguridad, Privacidad y Futuro Dominio `.cl`
* **Cero PII en logs:** Ningún servicio escribe `CustomerName`, `Commune` o `Phone` en consola.
* **XSS / URL Injection:** Escape automático de Razor y `Uri.EscapeDataString` sobre el mensaje completo de WhatsApp.
* **Dominio propio `.cl`:** Todas las rutas internas son relativas (`/`, `/productos`, `/contacto`, `data/products.json`); solo `SiteBaseUrl` en `SiteConfig` se actualizará al conectar el dominio definitivo.

## 3. Estrategia de Verificación
* `dotnet build` sin errores ni warnings de compilación.
* `dotnet test` con 100% de pruebas xUnit en verde.
* `dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist` verificando salida estática lista para Netlify.
