# Memoria del Proyecto (SDD) — Tutores de Musgo Sphagnum

## Estado General
* **SSOT:** `docs/especificacion_tecnica_ia.md` (v1 consolidada para stack C# / .NET 10).
* **Constitución:** `docs/constitution.md` (sincronizada con SSOT).
* **Fase actual:** `SPEC-002` implementada y validada (`51/51` pruebas xUnit en verde, `dist/` publicado, auditada en vivo con `chrome-devtools`). Listo para iniciar `SPEC-003` (Catálogo `/productos` + Carrito `localStorage` + WhatsApp).

## Decisiones Clave Consolidadas
* **Stack:** C# / .NET 10 + Blazor WebAssembly Standalone (sin Bootstrap) + CSS nativo (`DESIGN.md`) + xUnit, compilado estático para Netlify (`netlify.toml`).
* **Dominio puro (`Tutores.Domain`):** `SiteConfig`, `Product`/`CatalogValidator`/`CatalogQueries`, `ClpFormatter`, `Cart` (tope `99`, `Sanitize`, `checked`) y `WhatsAppQuoteBuilder`.
* **Portada `/` (`SPEC-002`):** `HeroSection`, `AnatomyComparisonSection` (SVG accesible + comparativa), `CareGuideSection` (`01`/`02`) y `HeightPreviewSection` (escala `50/70/100 cm` enlazando a `/productos?destacado=<slug>`), más 6 imágenes `.webp` temporales en `wwwroot/images/`.
* **Alcance V1 restante:** `SPEC-003` (Catálogo `/productos` + `localStorage` + WhatsApp) y `SPEC-004` (Contacto `/contacto` + Netlify Forms).

## Errores a Evitar
* No adelantar integraciones de V2 (API, Dapper, SQL Server, pagos) dentro de V1.
* No usar *em dash* (`—`) en UI o textos generados (regla `antislop` R-02).
* Mantener `font-size: 1.1875rem; font-weight: 700` en botones terracota (`#B85D3B`) y nunca usar `#B85D3B` como texto pequeño sobre fondos claros.

## Specs Activas
* `SPEC-001` (`specs/001-fundacion-y-dominio/`): **Implementada y validada** — Informe en `docs/informe-SPEC-001.html` y `.md`.
* `SPEC-002` (`specs/002-vista-home/`): **Implementada y validada** — Informe en `docs/informe-SPEC-002.html` y `.md`.
