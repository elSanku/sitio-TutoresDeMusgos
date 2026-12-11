# Especificación Técnica Maestra y Prompt de Contexto para Agente de IA (SSOT) — v1
## Sitio Web Tutores de Musgo Sphagnum — Catálogo y Cotizador Web (V1 MVP)

**Stack obligatorio:** C# / .NET 10 LTS, Blazor WebAssembly Standalone (compilado estático para Netlify y Netlify Forms), CSS nativo (sin librerías UI genéricas), xUnit.

> **Instrucción directa para el Agente de IA:** Este documento es la Fuente Única de Verdad (SSOT). No inventes reglas de negocio fuera de este documento. Implementa estrictamente las reglas identificadas (`RN-01`…`RN-06`), la arquitectura definida y los criterios de aceptación descritos aquí. Los puntos marcados como **`[PENDIENTE Pn]`** (sección 8) tienen un valor por defecto obligatorio que debes usar sin dejar `TODO` en el código. Si aparece un caso genuinamente no cubierto, detente y consulta antes de codificar.

### Convención de Trazabilidad SDD
* **Fases / Specs (`SPEC-001`…`SPEC-NNN`):** Cada fase del Plan de Construcción (sección 7) corresponde a una carpeta `specs/NNN-nombre/`. Todo bloque implementado lleva marcas `INI SPEC-XXX` y `FIN SPEC-XXX` en el comentario del lenguaje (sin sufijo de tarea).
* **Reglas (`RN-xx`):** Los planes (`plan.md`), tareas (`tasks.md`) y pruebas automatizadas referencian los IDs cubiertos (ej. `RN02_CalcularSubtotalCLP_RetornaSumaEntera`).

### Glosario Canónico

| Término | Significado exacto |
| :--- | :--- |
| **Tutor** | Soporte vertical autoportante de malla plástica rígida relleno de musgo *Sphagnum* natural, sin varilla interna ni componentes metálicos. |
| **Tramo de anclaje** | Sección inferior del tutor libre de musgo diseñada para enterrarse directamente en el sustrato de la maceta, otorgando rigidez mecánica. |
| **Carrito / Cotizador** | Estado en cliente (`localStorage`) que agrupa productos seleccionados, calcula subtotales en CLP y genera el pedido hacia WhatsApp en V1. |
| **CLP** | Peso chileno en formato entero (sin decimales, ej. `$12.990`). |

---

## 1. Arquitectura, Reglas Técnicas y Seguridad

### 1.1 Estructura del Proyecto
* `src/Tutores.Domain`: Entidades (`Product`, `CartItem`, `CheckoutForm`), invariantes puros, validadores, cálculo CLP y generador de mensaje/URL WhatsApp. Cero dependencias a Blazor, JSInterop o red.
* `src/Tutores.Web`: Blazor WebAssembly Standalone con vistas (`/`, `/productos`, `/contacto`), componentes accesibles, adaptadores de `localStorage` y cierre WhatsApp, `wwwroot/data/products.json` y CSS basado en `DESIGN.md`.
* `tests/Tutores.Domain.Tests`: Pruebas unitarias rápidas y deterministas con xUnit.

### 1.2 Reglas Técnicas Obligatorias
* **Desacoplamiento V1 → V2:** `Tutores.Web` consume contratos e interfaces (`ICartStorage`, `ICheckoutGateway`) y la lógica pura de `Tutores.Domain`. En V2, `Tutores.Api` (ASP.NET Core Minimal API + Dapper + SQL Server) compartirá `Tutores.Domain` sin reescribir el frontend.
* **HTML estático para Netlify Forms:** Dado que Blazor WASM renderiza en el cliente, `wwwroot/index.html` debe incluir un `<form name="contacto" data-netlify="true" netlify-honeypot="bot-field" hidden>` con los nombres exactos de los campos para que Netlify lo detecte en tiempo de build; la vista `/contacto` enviará los datos vía `HttpClient` (`FormUrlEncodedContent`).
* **Rendimiento y SEO:** Metadatos OpenGraph configurados, rutas SPA redirigidas en `netlify.toml` (`/* -> /index.html 200`), imágenes optimizadas (WebP) y enfoque Mobile-First.

### 1.3 Seguridad y Privacidad
* **Prevención XSS y URL injection:** Renderizado seguro con Razor y uso de `Uri.EscapeDataString` al construir enlaces `https://wa.me/...`.
* **Antispam:** Campo honeypot oculto (`bot-field`) en el formulario de contacto de Netlify.

---

## 2. Reglas de Negocio Numeradas (`RN-01` a `RN-06`)

* **`RN-01` (Catálogo de productos y packs):** El catálogo se define en `wwwroot/data/products.json` incluyendo al menos: Tutor 50 cm (Estándar), Tutor 70 cm (Mediano), Tutor 100 cm (Alto) y Packs promocionales (ej. Pack x2 o x3 unidades), con fotografía, alto, diámetro, apertura de malla y precio en CLP.
* **`RN-02` (Cálculo monetario en CLP):** Todos los precios unitarios, subtotales por ítem y total del carrito se calculan como enteros en CLP (`>= 0`) y se formatean con separador de miles chileno (`$XX.XXX`).
* **`RN-03` (Gestión del carrito en cliente):** El usuario puede agregar productos, incrementar/decrementar cantidades (mínimo `1`; al bajar de `1` o eliminar, se quita el ítem) y vaciar el carrito, persistiendo el estado en `localStorage` de forma resiliente ante JSON corrupto.
* **`RN-04` (Checkout V1 vía WhatsApp):** Para confirmar la cotización, el usuario completa `Nombre` (obligatorio), `Comuna` (obligatorio), `Teléfono/WhatsApp` (obligatorio) y `Notas` (opcional). Al confirmar, se valida la entrada, se genera un mensaje estructurado con el detalle de ítems, cantidades, subtotales, total en CLP y datos del cliente, y se abre `https://wa.me/<numero>?text=<mensaje>`.
* **`RN-05` (Contacto vía Netlify Forms):** La vista `/contacto` expone un formulario compatible con Netlify Forms (`Nombre`, `Email`, `Teléfono`, `Motivo`: *Consulta general / Pedido especial / Compra mayorista viveros*, `Mensaje`) con validación, honeypot antispam y enlace directo a WhatsApp e Instagram.
* **`RN-06` (Propuesta de valor y educación):** La vista principal (`/`) comunica los 3 diferenciadores (100% libre de óxido/pudrición sin varilla metálica, anclaje estructural directo/apilable, retención hídrica real con musgo *Sphagnum*) e incluye una guía breve de hidratación (evitar hidrofobia) e instalación en maceta.

---

## 3. Matriz de Flujos / Transiciones (`TR-01` a `TR-02`)

| ID | Origen | Destino | Actor | Guard / Condición obligatoria | Efecto |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `TR-01` | Carrito vacío / activo | Carrito actualizado | Visitante | `productId` válido en catálogo y `cantidad >= 1` entera. | Actualiza ítem/cantidad, recalcula total CLP y persiste en `localStorage`. |
| `TR-02` | Carrito con `>= 1` ítem | Cotización enviada a WhatsApp | Visitante | Campos obligatorios (`Nombre`, `Comuna`, `Teléfono`) válidos y no vacíos. | Construye URL `wa.me` con detalle completo en CLP y abre WhatsApp. |

---

## 4. Modelo de Datos (`Tutores.Domain` y `products.json`)

| Entidad | Propiedades clave | Restricciones |
| :--- | :--- | :--- |
| `Product` | `Id`, `Slug`, `Name`, `Category` (`tutor` \| `pack`), `HeightCm`, `DiameterCm`, `MeshApertureMm`, `PriceClp`, `Image`, `Alt`, `ShortDescription`, `Featured` | `Id` único, `PriceClp` entero `> 0`. |
| `CartItem` | `ProductId`, `Quantity` | `Quantity` entero `>= 1`. |
| `CheckoutForm` | `CustomerName`, `Commune`, `Phone`, `Notes` | `CustomerName`, `Commune`, `Phone` no vacíos. |

---

## 5. Mapa de Rutas y Vistas

| Ruta | Actor | Propósito y operaciones principales |
| :--- | :--- | :--- |
| `/` | Público | Home: Hero, 3 diferenciadores, guía de uso/cuidado, vista previa de catálogo y CTA hacia `/productos`. |
| `/productos` | Público | Catálogo completo con selector de cantidad, carrito/cotizador dinámico (`localStorage`) y checkout WhatsApp. |
| `/contacto` | Público | Formulario Netlify Forms (`netlify-honeypot`), botón WhatsApp, enlace Instagram y cobertura en Santiago. |
| *(Cualquier otra ruta / 404)* | Público | Página 404 personalizada con ilustración de tutor de musgo triste y botón para volver a `/`. |

---

## 6. Criterios de Aceptación Base (Given / When / Then)

* **`CA-01` (`RN-02`, `RN-03`, Carrito):** *Dado* un catálogo con productos en CLP, *cuando* el usuario agrega 2 unidades de un tutor y 1 pack, *entonces* el carrito calcula y formatea el subtotal exacto en `$XX.XXX`.
* **`CA-02` (`RN-04`, Checkout WhatsApp):** *Dado* un carrito con al menos 1 producto y datos válidos (`Nombre`, `Comuna`, `Teléfono`), *cuando* el usuario confirma el pedido, *entonces* se genera una URL `https://wa.me/...` válida con el resumen de productos, total CLP y datos de entrega.
* **`CA-03` (`RN-04`, Validación Checkout):** *Dado* un carrito vacío o campos obligatorios incompletos, *cuando* el usuario intenta confirmar, *entonces* el sistema bloquea el envío y devuelve errores claros en español.
* **`CA-04` (`RN-05`, Netlify Forms):** *Dado* el archivo compilado `wwwroot/index.html`, *cuando* se inspecciona el HTML estático, *entonces* contiene `<form name="contacto" data-netlify="true" netlify-honeypot="bot-field">` con todos los campos esperados.

---

## 7. Plan de Construcción por Fases (`SPEC-001`…`SPEC-004`)

1. **Fase 1 (`SPEC-001`) — Fundación .NET 10, Diseño (`DESIGN.md`), Dominio y Catálogo:**
   * Alcance: Solución `.sln` (`Tutores.Domain`, `Tutores.Web`, `Tutores.Domain.Tests`), `netlify.toml`, `DESIGN.md`, layout base con SEO/OpenGraph, entidades y reglas de dominio en C#, `products.json` y pruebas xUnit.
   * **DoD:** `dotnet test` y `dotnet publish` en verde.
2. **Fase 2 (`SPEC-002`) — Vista Principal (`/` - Home):**
   * Alcance: Hero section, bloque de 3 diferenciadores, guía de hidratación/instalación y vista previa de medidas más vendidas, Mobile-First y WCAG AA.
   * **DoD:** Vista `/` compilada sin errores, responsive en móvil/escritorio y auditada con `antislop-ui`.
3. **Fase 3 (`SPEC-003`) — Vista Catálogo (`/productos`) + Carrito y Checkout WhatsApp:**
   * Alcance: Tarjetas de producto con especificaciones técnicas, adaptador `localStorage` vía JSInterop, drawer/panel de carrito ergonómico en móvil y formulario de cierre hacia `wa.me`.
   * **DoD:** Flujo completo probado en xUnit y verificado en navegador móvil/escritorio.
4. **Fase 4 (`SPEC-004`) — Vista Contacto (`/contacto`), Página 404 y Validación Final V1:**
   * Alcance: Formulario Netlify Forms (placeholder oculto en `index.html` + envío por `HttpClient` con detección de entorno local), estado de confirmación con tutor feliz animado, enlaces directos (WhatsApp, Instagram, cobertura Santiago), página 404 personalizada y verificación integral de las 3 vistas/SEO/accesibilidad.
   * **DoD:** Las 3 vistas + 404 listas para despliegue continuo en Netlify.

---

## 8. Decisiones con Valor por Defecto Provisional (`[PENDIENTE Pn]`)

| ID | Tema | Valor por defecto obligatorio en el MVP |
| :--- | :--- | :--- |
| `P1` | Nombre comercial de la marca | **Musgo Vivo** *(configurable en `SiteConfig`)*. |
| `P2` | Número WhatsApp de ventas | `56900000000` *(placeholder configurable)*. |
| `P3` | Cuenta de Instagram | `@musgovivo.cl` *(placeholder configurable)*. |
| `P4` | Precios referenciales CLP | Tutor 50 cm: `$6.990`, Tutor 70 cm: `$8.990`, Tutor 100 cm: `$11.990`, Pack x2 (70 cm): `$15.990`, Pack x3 Mix (50+70+100 cm): `$24.990`. |

---

## 9. Fuera de Alcance / Diferido a V2

* Backend `Tutores.Api` (ASP.NET Core Minimal API + Dapper + SQL Server / Azure SQL).
* Pasarela de pagos Chile (Mercado Pago, Flow, Webpay Plus).
* Worker Service / Outbox para correos transaccionales automáticos (Resend / Brevo).
* Cálculo automático de tarifas de despacho por comuna y envío a regiones (Starken / Chilexpress).
* Gestión y bloqueo de stock en tiempo real.
