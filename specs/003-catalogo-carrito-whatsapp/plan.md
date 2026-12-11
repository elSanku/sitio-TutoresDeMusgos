# Plan Técnico — SPEC-003: Catálogo (`/productos`), Carrito y Checkout WhatsApp

## 1. Arquitectura y Responsabilidades por Capa (según `AGENTS.md`)

1. **`src/Tutores.Domain` (Extensión pura):**
   * `Checkout/SantiagoCommunes.cs`: Catálogo cerrado de comunas urbanas de Santiago en orden alfabético + constante `"Otra comuna"` (`RF-6`), probado con xUnit.
   * `Entities/Product.cs` (`CatalogQueries`): Método puro `FilterByCategory(IEnumerable<Product>?, ProductCategory?)` para filtros `Todos / Tutores / Packs` (`RF-2`).

2. **`src/Tutores.Web/Infrastructure/` (Adaptadores desacoplados V1 → V2):**
   * `ICartStorage.cs` & `LocalStorageCartAdapter.cs`: Lee/escribe `List<CartItem>` en `localStorage` bajo clave `musgo_vivo_cart_v1` vía `IJSRuntime` (`wwwroot/js/cartInterop.js` mínimo — disciplina Ponytail). Captura `JSException` / `JsonException` (modo privado, cuota, JSON malformado) operando en memoria sin lanzar excepciones no controladas ni registrar PII.
   * `ICheckoutGateway.cs` & `WhatsAppCheckoutGateway.cs`: En V1 delega en `WhatsAppQuoteBuilder` (`Tutores.Domain`) y abre la URL vía JSInterop (`window.open(url, '_blank', 'noopener,noreferrer')`), devolviendo la URL generada para mostrar el enlace de respaldo `"Abrir WhatsApp"` (`RF-6`). En V2 será reemplazable por una pasarela de pagos sin tocar la UI.

3. **`src/Tutores.Web/Services/CartStateService.cs` (Estado compartido en sesión):**
   * Servicio `Scoped` registrado en `Program.cs`, inyectado en `MainLayout.razor` y `Productos.razor`.
   * Mantiene `Cart`, el catálogo cargado en memoria (sin borrar `localStorage` si `CatalogService` falla en una carga), evento `OnChange` para sincronizar `Cotizar (N)` en la barra superior en `/`, `/productos` y `/contacto`, y evento/acción `RequestOpenCart()` para que hacer clic en `Cotizar (N)` estando en `/productos` abra el drawer móvil o enfoque el panel en escritorio (`RF-4`, `RF-5`).

4. **`src/Tutores.Web/wwwroot/js/cartInterop.js` (Mínimo JSInterop):**
   * `getCart()`, `setCart(json)` con `try/catch` seguro.
   * `openWhatsApp(url)` (`window.open(..., '_blank', 'noopener,noreferrer')`).
   * `scrollToProduct(slug)` (`scrollIntoView({ behavior: 'smooth', block: 'center' })`).
   * `lockBodyScroll(locked)` + manejo de foco inicial / trampa de foco / `Escape` en el drawer modal móvil (`RF-4`).

5. **`src/Tutores.Web/Components/Catalog/` & `Pages/Productos.razor`:**
   * `ProductCard.razor`: Imagen WebP (`loading="lazy"`, `aspect-ratio: 3/4`), alto/diámetro/apertura de malla, precio CLP (`ClpFormatter`), badge discreto de `"Medida seleccionada"` solo si coincide `?destacado`, selector `1..99` (`+/-` `>= 44px`), botón `"Agregar"` que resetea a `1` y avisa vía `aria-live="polite"`.
   * `CartPanel.razor`: Único árbol DOM reutilizado como drawer modal en móvil (`< 62rem`) y panel `sticky` en escritorio (`>= 62rem`), evitando IDs duplicados. Incluye lista de ítems con `+/-` (`>= 44px`), eliminar, confirmación en dos pasos para `"Vaciar carrito"`, estado vacío en español y formulario de checkout (`Nombre`, selector `Comuna` + campo condicional `"Otra comuna"`, `Teléfono`, `Notas`), más enlace de respaldo `"Abrir WhatsApp"` tras confirmar.
   * `Pages/Productos.razor` (`@page "/productos"`): Lee `[SupplyParameterFromQuery(Name = "destacado")]`, gestiona estado de carga/error (`RF-8`), filtros `Todos / Tutores / Packs`, renderiza la grilla + `CartPanel` + barra inferior móvil fija (`"Cotizar (N) · $XX.XXX"`, visible cuando `TotalUnits > 0`) con `padding-bottom` adecuado en móvil.
   * `Layout/MainLayout.razor`: Inicializa `CartStateService` en `OnAfterRenderAsync(firstRender)`, suscribe `OnChange` para mostrar `Cotizar (N)` real en todas las rutas y maneja el clic inteligente cuando el usuario ya está en `/productos`.

## 2. Estrategia de Verificación
* `dotnet build --no-restore` (`0` errores, `0` advertencias).
* `dotnet test --no-restore --no-build` (pruebas previas + nuevas pruebas de `FilterByCategory` y `SantiagoCommunes`).
* `dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist`.
* Inspección en vivo con `chrome-devtools` (`360px` y `1280px`) probando filtros, `?destacado`, agregar/modificar/recargar `localStorage`, drawer móvil, validación de `"Otra comuna"` y generación de enlace `wa.me`.
