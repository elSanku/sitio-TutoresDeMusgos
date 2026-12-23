# Spec 007 — SEO Técnico, Metadatos por Ruta y Datos Estructurados (SPEC-007)

Estado: implementada
Reglas SSOT cubiertas: RN-05, RN-06, CA-01, DESIGN.md

## Contexto y objetivo
El sitio Blazor WebAssembly Standalone (`SPEC-001`–`SPEC-006`) cuenta actualmente con etiquetas meta estáticas fijas en `wwwroot/index.html` apuntando al Home y con `og:image` apuntando a `icon-192.png`. Carece de `robots.txt`, `sitemap.xml`, `<link rel="icon">`, metadatos `<HeadContent>` diferenciados por ruta (`Home`, `Productos`, `Contacto`, `NotFound`) y datos estructurados JSON-LD (`LocalBusiness` y `Product`/`Offer` en CLP). Esta spec incorpora la base SEO técnica completa en español para Chile y adopta la marca propia **El Weon de los Tutores**.

## Decisiones alineadas
* **Marca propia y dominio base:** Se adopta **"El Weon de los Tutores"** (`@elweondelostutores`, `https://elweondelostutores.cl`) en `wwwroot/appsettings.json`, `index.html`, `robots.txt`, `sitemap.xml` y metadatos por ruta (manteniendo los valores por defecto de `SiteConfig` en dominio para retrocompatibilidad con pruebas previas).
* **Imagen social `og:image`:** Se genera `wwwroot/images/og-tutores.jpg` (`1200×630`) con identidad editorial (`#112217` / `#F4EFE6` / `#B85D3B`) compatible con WhatsApp y redes sociales.
* **Builder puro en dominio:** Se implementa `SeoStructuredDataBuilder` en `Tutores.Domain` para construir canonicals y JSON-LD deterministas cubiertos por pruebas unitarias xUnit.
* **Rutas indexables:** `/`, `/productos` y `/contacto` en `sitemap.xml`; `NotFound.razor` marcado con `noindex, nofollow`.

## Requisitos funcionales (EARS)
* **RF-1 (Rastreabilidad `robots.txt` y `sitemap.xml`):** EL SISTEMA expondrá `robots.txt` y `sitemap.xml` en `wwwroot/` declarando las rutas públicas indexables (`/`, `/productos`, `/contacto`) bajo `https://elweondelostutores.cl`.
* **RF-2 (Icono y Open Graph / Twitter Cards):** EL SISTEMA declarará `<link rel="icon">` en `index.html`, actualizará `og:image` a `images/og-tutores.jpg` (`1200×630`) y agregará `og:site_name`, `og:image:width`, `og:image:height` y `twitter:card="summary_large_image"`.
* **RF-3 (Metadatos por ruta con `<HeadContent>`):** EL SISTEMA definirá `<PageTitle>` y `<HeadContent>` propio en `Home.razor`, `Productos.razor`, `Contacto.razor` y `NotFound.razor` (con `canonical`, `meta[name="description"]`, `og:title`, `og:description`, `og:url` y `robots="noindex, nofollow"` en `NotFound`).
* **RF-4 (Datos estructurados JSON-LD):**
  - CUANDO el usuario visite `/`, EL SISTEMA inyectará JSON-LD de tipo `LocalBusiness` / `Store` para Santiago, Chile.
  - CUANDO el catálogo cargue en `/productos`, EL SISTEMA inyectará JSON-LD de tipo `ItemList` con elementos `Product` y `Offer` en moneda `CLP` generados desde `Tutores.Domain`.

## Requisitos no funcionales
* **RNF-1:** Todo texto visible y metadato SEO en español (`es_CL`), sin dependencias externas ni librerías NuGet adicionales.
* **RNF-2:** Generación de JSON-LD y canonicals probada de forma determinista con xUnit en `Tutores.Domain.Tests`.

## Criterios de finalización (DoD)
* `spec.md`, `plan.md` y `tasks.md` ejecutados con marcas `INI SPEC-007` / `FIN SPEC-007`.
* `dotnet build` y `dotnet test` en verde.
* `MEMORY.md` actualizado e informe generado en `docs/informe-SPEC-007.md` y `.html`.
