# Plan Técnico — SPEC-007: SEO Técnico, Metadatos por Ruta y Datos Estructurados

## 1. Arquitectura y responsabilidades por capa
* **`Tutores.Domain` (`Seo/SeoStructuredDataBuilder.cs`):**
  - `BuildCanonicalUrl(SiteConfig config, string relativePath)`: Normaliza `SiteBaseUrl` y combina rutas limpias sin barra duplicada (`/` para Home, `/productos`, `/contacto`).
  - `BuildLocalBusinessJsonLd(SiteConfig config)`: Serializa con `System.Text.Json` un objeto `LocalBusiness` / `Store` (`@context`, `@type`, `name`, `url`, `image`, `telephone`, `sameAs`, `areaServed`, `address` en Santiago, CL).
  - `BuildCatalogJsonLd(SiteConfig config, IEnumerable<Product>? products)`: Serializa un `ItemList` con `ListItem` -> `Product` (`name`, `description`, `image`, `sku`, `brand`, `offers` con `Offer`, `priceCurrency: "CLP"`, `price`, `availability`).
* **`Tutores.Web`:**
  - `wwwroot/appsettings.json`: Actualizar `BrandName` a `"El Weon de los Tutores"`, `InstagramHandle` a `"@elweondelostutores"`, `SiteBaseUrl` a `"https://elweondelostutores.cl"`.
  - `wwwroot/images/og-tutores.jpg`: Imagen editorial `1200×630` para `og:image` y `twitter:image`.
  - `wwwroot/robots.txt` y `wwwroot/sitemap.xml`: Directivas de rastreo e indexación para `/`, `/productos` y `/contacto`.
  - `wwwroot/index.html`: Declarar `<link rel="icon" type="image/png" href="icon-192.png" />`, `<title>` con la nueva marca, `og:site_name`, `og:image` (`1200×630`), `og:image:width`, `og:image:height` y `twitter:card="summary_large_image"`.
  - `Pages/Home.razor`, `Pages/Productos.razor`, `Pages/Contacto.razor`, `Pages/NotFound.razor`: Inyectar `SiteConfig`, renderizar `<PageTitle>` y `<HeadContent>` dinámico (incluyendo `<script type="application/ld+json">` vía `MarkupString` en Home y Productos, y `<meta name="robots" content="noindex, nofollow" />` en `NotFound`).
* **`Tutores.Domain.Tests` (`SeoStructuredDataBuilderTests.cs`):**
  - Validar `BuildCanonicalUrl`, JSON válido de `BuildLocalBusinessJsonLd` y `BuildCatalogJsonLd` (moneda `CLP`, precios enteros, manejo de catálogo nulo/vacío).

## 2. Estrategia de verificación
* `dotnet build --no-restore` (0 advertencias, 0 errores)
* `dotnet test --no-build` (suite xUnit completa en verde)
