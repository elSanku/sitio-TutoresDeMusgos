# Spec 001 — Fundación, Dominio y Catálogo Base (SPEC-001)

Estado: implementada
Reglas SSOT cubiertas: RN-01, RN-02, RN-03, RN-04, TR-01, TR-02, CA-01, CA-02, CA-03

## Contexto y objetivo
El emprendimiento necesita una base sólida y desacoplada para su plataforma web de tutores verticales de musgo *Sphagnum* en Santiago, Chile. Esta primera fase establece las reglas puras del negocio (catálogo de medidas/packs, cálculos monetarios en CLP, gestión del carrito y generación de cotizaciones hacia WhatsApp), la configuración inicial del sitio para despliegue estático y la estructura visual base aprobada en `DESIGN.md`.

## Usuarios
* **Visitante / Comprador:** Persona en Santiago que navega desde móvil o escritorio, consulta productos en CLP, arma una cotización y la envía por WhatsApp.
* **Administrador del emprendimiento:** Dueño del negocio que actualiza catálogo, precios, número de WhatsApp y URL pública editando los archivos estáticos de configuración del sitio en V1 (sin módulo administrativo web).

## Historias de usuario
* **HU-1.** Como visitante, quiero ver el catálogo con medidas claras y precios en pesos chilenos para comparar opciones rápidamente.
* **HU-2.** Como comprador, quiero agregar tutores o packs a mi cotización, ajustar cantidades y ver el total exacto en CLP sin decimales.
* **HU-3.** Como comprador, quiero confirmar mi pedido con mis datos básicos de entrega para enviarlo estructurado a WhatsApp en un solo paso.
* **HU-4.** Como dueño del negocio, quiero que la lógica de negocio y el catálogo estén desacoplados de la interfaz para evolucionar a pagos en línea en V2 sin reescribir el sistema.

## Requisitos funcionales (EARS)
* **RF-1 (`RN-01`, `P4`):** EL SISTEMA mantendrá un catálogo estructurado de productos que incluya al menos Tutor 50 cm (Estándar), Tutor 70 cm (Mediano), Tutor 100 cm (Alto) y Packs promocionales (`P4`), cada uno con `Id` único, `Slug` único, `Name`, `Category` (`tutor` | `pack`), `HeightCm` (en packs mixtos representa la altura máxima de referencia), `DiameterCm`, `MeshApertureMm`, `PriceClp` entero `> 0`, `Image`, `Alt` obligatorio, `ShortDescription` y `Featured`.
* **RF-2 (`RN-02`):** EL SISTEMA calculará el subtotal por ítem y el total de la cotización exclusivamente en pesos chilenos enteros (`>= 0`) y los formateará con separador de miles chileno (`$XX.XXX`, ej. `$0`, `$8.990`, `$1.234.567`) de forma independiente a la configuración regional del navegador.
* **RF-3 (`RN-03`, `TR-01`):**
  * CUANDO el comprador agregue un producto válido con cantidad entera entre `1` y `99`, EL SISTEMA acumulará la cantidad si el producto ya existía en el carrito (respetando el máximo de `99` unidades por ítem) y recalculará el total CLP.
  * SI se intenta agregar un producto inexistente o una cantidad `< 1`, ENTONCES EL SISTEMA rechazará la operación sin alterar los ítems previos.
  * CUANDO se modifique o decremente la cantidad de un ítem existente por debajo de `1`, EL SISTEMA eliminará dicho ítem; quitar un ítem ausente será idempotente.
  * CUANDO se solicite vaciar el carrito, EL SISTEMA eliminará todos los ítems dejando el total en `$0`; al reconstruir un carrito desde datos externos, descartará ítems con producto inexistente o cantidad `< 1`.
* **RF-4 (`RN-04`, `TR-02`, `P2`):** CUANDO el comprador confirme una cotización con al menos un ítem y datos obligatorios válidos (`Nombre` no vacío, `Comuna` no vacía, `Teléfono` con al menos `8` dígitos tras recortar espacios, y `Notas` opcional), EL SISTEMA conservará el carrito en cliente, generará un mensaje estructurado con detalle de ítems, cantidades, subtotales por ítem, total en CLP y datos de entrega, y construirá un enlace `https://wa.me/<numero_solo_digitos>?text=<mensaje_codificado>` preservando caracteres especiales (`&`, `?`, `#`, `+`, `ñ`/acentos y saltos de línea).
* **RF-5 (`RN-04`, `TR-02`):** SI el carrito está vacío o falla la validación de `Nombre`, `Comuna` o `Teléfono` (vacíos, solo espacios o teléfono `< 8` dígitos), ENTONCES EL SISTEMA impedirá generar la cotización y devolverá mensajes de error descriptivos en español.
* **RF-6 (`SSOT §1.2, §5, §7`, `P1`–`P3`):** EL SISTEMA dispondrá de una estructura base navegable con barra superior separada (`Inicio` `/`, `Productos` `/productos`, `Contacto` `/contacto` —como vistas base navegables sin 404 hasta `SPEC-002`..`SPEC-004`— y botón `Cotizar (N)` mostrando unidades totales del carrito), metadatos SEO/OpenGraph en español con URL base configurable (`SiteBaseUrl` para transición a dominio `.cl`) y configuración de despliegue estático para rutas SPA.

## Requisitos no funcionales
* **RNF-1 (Idioma y formato):** Interfaz, errores y metadatos 100% en español (Chile); moneda CLP entera sin decimales.
* **RNF-2 (Desacoplamiento V1 → V2):** Las reglas de negocio y cálculos de dominio no deben depender de Blazor, DOM ni almacenamiento del navegador.
* **RNF-3 (Privacidad y Seguridad — `Ley 21.719`):** Cero volcado de PII (`Nombre`, `Comuna`, `Teléfono`) en logs de consola; escape seguro en renderizado y `Uri.EscapeDataString` en URLs WhatsApp.
* **RNF-4 (Diseño y Accesibilidad base):** Tokens y tipografía de `DESIGN.md` (`docs/design-reference.jpg`), atributo `lang="es"`, landmarks semánticos (`header`, `nav`, `main`, `footer`), foco visible y áreas táctiles `>= 44px`.

## Casos límite y Criterios de Aceptación (Given / When / Then)
* **`CA-01` (`RN-02`, `RN-03`):** *Dado* un catálogo con productos en CLP, *cuando* se agregan 2 unidades de Tutor 70 cm (`$8.990`) y 1 Pack x2 (`$15.990`), *entonces* el total calculado es `33970` y se formatea como `$33.970`.
* **`CA-02` (`RN-04`, `TR-02`):** *Dado* un carrito con al menos 1 ítem y datos válidos (`Nombre`: `"Ana Ñancupil"`, `Comuna`: `"Ñuñoa"`, `Teléfono`: `"+56 9 8765 4321"`, `Notas`: `"Depto 402 & timbre malo?"`), *cuando* se solicita generar el cierre por WhatsApp, *entonces* se obtiene una URL `https://wa.me/56900000000?text=...` válida que incluye subtotales por ítem, total CLP y caracteres especiales codificados sin romper la query.
* **`CA-03` (`RN-04`, `TR-02`):** *Dado* un carrito vacío o un formulario con espacios en blanco / teléfono con menos de 8 dígitos, *cuando* se intenta confirmar el pedido, *entonces* la validación falla devolviendo mensajes descriptivos en español.
* **`CL-01` (`RN-01`):** *Dado* el catálogo inicial, *cuando* se valida su estructura, *entonces* contiene los 3 tutores (`50`, `70`, `100` cm) y packs con `Id`/`Slug` únicos, `PriceClp > 0` y `Alt` no vacío.
* **`CL-02` (`RN-03`, `TR-01`):** *Dado* un carrito con un ítem, *cuando* se agrega el mismo producto se acumula la cantidad; *cuando* se actualiza a `0` se elimina; *cuando* se agrega un producto inexistente o cantidad `0` se rechaza sin alterar el carrito; y *cuando* se reconstruye desde datos corruptos se descartan ítems inválidos.
* **`CL-03` (`RN-02`):** *Dado* montos límite (`0` y `1234567`), *cuando* se formatean a CLP, *entonces* producen `"$0"` y `"$1.234.567"` independientemente del locale del sistema.

## Fuera de alcance
* Diseño e implementación completa de las secciones de la portada `/` (`SPEC-002`).
* Vista interactiva completa del catálogo `/productos` y persistencia en `localStorage` en navegador (`SPEC-003`).
* Vista `/contacto` y formulario Netlify Forms (`SPEC-004`).
* Pasarelas de pago, base de datos SQL Server, Dapper, correos transaccionales y control de stock (diferido a V2).

## Criterios de finalización (Definition of Done)
* Solución .NET 10, dominio, catálogo base, layout navegable inicial y configuración Netlify compilando limpiamente (`dotnet build` y `dotnet publish`).
* Suite de pruebas unitarias xUnit cubriendo `CA-01`–`CA-03` y `CL-01`–`CL-03` en verde (`dotnet test`).
* Tokens base de `DESIGN.md` aplicados en la estructura inicial.
