# Tareas — SPEC-007: SEO Técnico, Metadatos por Ruta y Datos Estructurados

- [x] **T1. Implementar `SeoStructuredDataBuilder` en `Tutores.Domain` y pruebas unitarias xUnit.** RF-3, RF-4 (`RN-05`)
  - Hecho cuando: `BuildCanonicalUrl`, `BuildLocalBusinessJsonLd` y `BuildCatalogJsonLd` generen JSON-LD válido en `CLP` y pasen `SeoStructuredDataBuilderTests`.
- [x] **T2. Actualizar `appsettings.json` con marca propia, generar `og-tutores.jpg` (`1200×630`) y crear `robots.txt` / `sitemap.xml`.** RF-1, RF-2 (`RN-05`, `RN-06`)
  - Hecho cuando: Existan `wwwroot/robots.txt`, `wwwroot/sitemap.xml`, `wwwroot/images/og-tutores.jpg` (`1200×630`) y `wwwroot/appsettings.json` actualizado.
- [x] **T3. Actualizar `wwwroot/index.html` con `<link rel="icon">`, Open Graph `1200×630` y Twitter Cards.** RF-2 (`RN-06`)
  - Hecho cuando: `index.html` declare favicon, `og:site_name`, `og:image` (`1200×630`) y `twitter:card="summary_large_image"` con la marca propia.
- [x] **T4. Implementar `<HeadContent>` por ruta y JSON-LD en `Home`, `Productos`, `Contacto` y `NotFound`.** RF-3, RF-4 (`CA-01`, `RN-05`)
  - Hecho cuando: Cada página defina sus metadatos únicos, `NotFound` incluya `noindex, nofollow`, y Home/Productos inyecten JSON-LD.
- [x] **T5. Validar `dotnet build` / `dotnet test`, actualizar `MEMORY.md` y generar informe `SPEC-007`.** RF-1..RF-4 (`RN-05`, `RN-06`)
  - Hecho cuando: Compilación y todas las pruebas xUnit pasen en verde, y existan `MEMORY.md` y `docs/informe-SPEC-007.{md,html}`.
