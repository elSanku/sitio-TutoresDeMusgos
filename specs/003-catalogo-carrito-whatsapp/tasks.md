# Tareas — SPEC-003: Catálogo (`/productos`), Carrito y Checkout WhatsApp

- [x] **T1. Agregar `FilterByCategory` y `SantiagoCommunes` en `Tutores.Domain` con pruebas xUnit.** RF-2, RF-6 (`RN-01`, `RN-04`)
  - Hecho cuando: `dotnet test` pasa pruebas de filtrado por categoría y listado alfabético de comunas urbanas de Santiago.

- [x] **T2. Implementar `wwwroot/js/cartInterop.js`, adaptadores `ICartStorage` / `LocalStorageCartAdapter` e `ICheckoutGateway` / `WhatsAppCheckoutGateway` y `CartStateService`.** RF-4, RF-5, RF-6, RNF-3 (`RN-03`, `RN-04`, `CA-10`)
  - Hecho cuando: `CartStateService` gestiona estado en memoria + `localStorage` resiliente (JSON corrupto/bloqueado), sincroniza `OnChange` y compila sin errores.

- [x] **T3. Conectar `MainLayout.razor` con `CartStateService` para hidratar `Cotizar (N)` en todas las rutas y enfocar/abrir carrito en `/productos`.** RF-4 (`CA-10`)
  - Hecho cuando: `/` , `/productos` y `/contacto` muestran el contador real de unidades tras recargar y el botón en `/productos` abre el drawer o enfoca el panel.

- [x] **T4. Implementar `ProductCard.razor` y `Productos.razor` (filtros `Todos / Tutores / Packs`, `?destacado=<slug>`, carga/error resiliente y selector `1..99`).** RF-1, RF-2, RF-3, RF-8 (`CA-09`, `CA-12`)
  - Hecho cuando: `/productos` lista los 5 productos con especificaciones técnicas, filtra sin recargar, resalta y hace scroll a `?destacado`, y degrada limpio ante fallo.

- [x] **T5. Implementar `CartPanel.razor` (único árbol DOM: drawer modal móvil + panel escritorio, confirmación vaciar, formulario `Comuna` + `"Otra comuna"`, WhatsApp + enlace respaldo) y barra inferior móvil + CSS `DESIGN.md` en `app.css`.** RF-4, RF-6, RF-7, RNF-1, RNF-2 (`CA-10`, `CA-11`)
  - Hecho cuando: flujo completo funciona en `360px` y `1280px` sin overflow, con `dotnet build`, `dotnet test` y `dotnet publish` en verde.
