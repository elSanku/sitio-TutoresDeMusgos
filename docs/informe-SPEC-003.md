# Informe Técnico — SPEC-003: Catálogo (`/productos`), Carrito y Checkout WhatsApp

> **Propósito:** Documento didáctico de cierre para desarrolladores junior o semi senior que explica **qué** se construyó en `/productos`, **cómo** fluye el estado entre `localStorage`, `CartStateService` y `Tutores.Domain`, y **qué** mejoras se detectaron al auditar críticamente la entrega.

* **Spec de referencia:** `specs/003-catalogo-carrito-whatsapp/spec.md`
* **Estado:** Implementada y validada
* **Reglas SSOT cubiertas:** `RN-01`, `RN-02`, `RN-03`, `RN-04`, `TR-01`, `TR-02`, `CA-01`–`CA-03`, `CA-09`–`CA-12`

---

## 1. Resumen Ejecutivo (Qué Problema Resuelve)
Habilita la vista `/productos` con el catálogo completo (tutores de `50`, `70`, `100` cm y packs), filtros sin recarga (`Todos / Tutores / Packs`), resaltado por `?destacado=<slug>`, carrito persistente en `localStorage` sincronizado con la barra superior en todo el sitio, barra inferior móvil con drawer modal accesible y checkout estructurado hacia `https://wa.me/...` con selector de 32 comunas de Santiago más `"Otra comuna"`.

---

## 2. Mapa de Componentes y Archivos Creados / Editados

| Capa / Módulo | Archivo | Responsabilidad |
| :--- | :--- | :--- |
| **Dominio** | `src/Tutores.Domain/Entities/Product.cs`, `Checkout/SantiagoCommunes.cs` | `FilterByCategory` (filtrado puro) y listado alfabético de 32 comunas urbanas + `ResolveSelectedCommune`. |
| **Infraestructura (V1→V2)** | `src/Tutores.Web/Infrastructure/ICartStorage.cs`, `LocalStorageCartAdapter.cs`, `ICheckoutGateway.cs`, `WhatsAppCheckoutGateway.cs` | Interfaces desacopladas para persistir en `localStorage` (tolerante a JSON corrupto o modo privado) y abrir WhatsApp devolviendo enlace de respaldo. |
| **Estado Compartido** | `src/Tutores.Web/Services/CartStateService.cs`, `CatalogService.cs` | Mantiene el `Cart` en sesión, sincroniza `Cotizar (N)` vía `OnChange` y cachea el catálogo exitoso para evitar peticiones duplicadas. |
| **JSInterop mínimo** | `src/Tutores.Web/wwwroot/js/cartInterop.js` | `localStorage` seguro (`try/catch`), `openWhatsApp`, `scrollToProduct` (respetando `prefers-reduced-motion`), trampa de foco, `Escape` y bloqueo de scroll del drawer. |
| **UI · Catálogo y Carrito** | `Pages/Productos.razor`, `Components/Catalog/ProductCard.razor`, `CartPanel.razor`, `Layout/MainLayout.razor`, `wwwroot/css/app.css` | Tarjetas técnicas, filtros, barra inferior móvil, único árbol DOM para drawer móvil / panel escritorio y formulario de checkout. |
| **Pruebas (xUnit)** | `tests/Tutores.Domain.Tests/CatalogValidatorTests.cs`, `SantiagoCommunesTests.cs` | 10 pruebas nuevas (`66/66` totales en verde). |

---

## 3. Decisiones Técnicas Clave y Hallazgos Corregidos en Auditoría Crítica
Durante la validación, pusimos a prueba la implementación buscando fallos sutiles y corregimos 4 bugs reales antes de cerrar:
1. **Desincronización del input de cantidad en Blazor (`ProductCard.razor`):** Se reemplazó `@bind` numérico por `value="@_quantityText"` + `@onchange` para que al escribir `0` o `500` y hacer clamp a `1`/`99`, el DOM nunca quede mostrando un número distinto al real.
2. **Drawer móvil redimensionado a escritorio (`cartInterop.js`):** Al ampliar la ventana con el drawer abierto, JS ahora notifica a Blazor (`OnDrawerEscapeRequested`) para limpiar `IsDrawerOpen` y no dejar `role="dialog" aria-modal="true"` activo en escritorio.
3. **Retorno de foco al vaciar el carrito en móvil (`cartInterop.js`):** Si `#mobile-cart-trigger` desaparece al vaciar, el foco vuelve de forma segura a `#header-cart-trigger`.
4. **Enlace respaldo `"Abrir WhatsApp"` obsoleto (`CartPanel.razor`):** Cualquier edición en `Nombre`, `Comuna`, `Teléfono` o `Notas` limpia el enlace previo para evitar enviar datos antiguos.

---

## 4. Cómo Verificar Esta Entrega
1. `dotnet build --no-restore` (`0` errores, `0` advertencias).
2. `dotnet test --no-restore --no-build` (`66/66` pruebas xUnit en verde).
3. `dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist`.
4. Abrir `/productos?destacado=tutor-70-cm-mediano` en móvil (`360px`) y escritorio (`1280px`), probar filtros, agregar unidades, recargar la página y confirmar el enlace de WhatsApp.
