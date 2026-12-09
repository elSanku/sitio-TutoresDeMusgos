# Tareas — SPEC-001: Fundación, Dominio y Catálogo Base

- [x] **T1. Crear solución .NET 10 (`TutoresMusgo.sln`) y configuración Netlify.** RF-6 (`SSOT §1.1, §1.2`)
  - Hecho cuando: existen `src/Tutores.Domain`, `src/Tutores.Web` (Blazor WASM sin Bootstrap), `tests/Tutores.Domain.Tests` (xUnit) y `netlify.toml`, y `dotnet build` compila en verde.

- [x] **T2. Crear configuración pública `SiteConfig` y catálogo inicial `products.json`.** RF-1, RF-6 (`RN-01`, `P1`–`P4`)
  - Hecho cuando: `SiteConfig` expone marca, WhatsApp, Instagram y `SiteBaseUrl` configurable, y `wwwroot/data/products.json` contiene los 3 tutores (`50`, `70`, `100` cm) y 2 packs con todos los campos requeridos.

- [x] **T3. Implementar entidad `Product` y `CatalogValidator` en `Tutores.Domain` con pruebas xUnit.** RF-1 (`RN-01`, `CL-01`)
  - Hecho cuando: `dotnet test` ejecuta `RN01_CatalogValidator_*` validando unicidad de `Id`/`Slug`, `PriceClp > 0` y `Alt` obligatorio.

- [x] **T4. Implementar `ClpFormatter` en `Tutores.Domain` con pruebas xUnit.** RF-2 (`RN-02`, `CA-01`, `CL-03`)
  - Hecho cuando: `dotnet test` ejecuta `RN02_ClpFormatter_*` verificando `$0`, `$8.990`, `$33.970` y `$1.234.567` independiente del locale.

- [x] **T5. Implementar `Cart` y `CartItem` en `Tutores.Domain` con pruebas xUnit.** RF-3 (`RN-03`, `TR-01`, `CL-02`)
  - Hecho cuando: `dotnet test` ejecuta `RN03_Cart_*` validando acumulación, tope `99`, eliminación al bajar de `1`, vaciado, rechazo de inválidos y sanitización.

- [x] **T6. Implementar `CheckoutForm` y `WhatsAppQuoteBuilder` en `Tutores.Domain` con pruebas xUnit.** RF-4, RF-5 (`RN-04`, `TR-02`, `CA-02`, `CA-03`)
  - Hecho cuando: `dotnet test` ejecuta `RN04_WhatsApp_*` validando campos obligatorios, teléfono `>= 8` dígitos, subtotales por ítem y codificación segura de caracteres especiales.

- [x] **T7. Implementar `index.html`, tokens CSS de `DESIGN.md`, `MainLayout.razor` y rutas base (`/`, `/productos`, `/contacto`).** RF-6, RNF-1, RNF-4
  - Hecho cuando: `dotnet build` y `dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist` terminan en verde y las 3 rutas navegan sin 404.
