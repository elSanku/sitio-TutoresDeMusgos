# Memoria del Proyecto (SDD) — Tutores de Musgo Sphagnum

## Estado General
* **SSOT:** `docs/especificacion_tecnica_ia.md` (v1 consolidada para stack C# / .NET 10).
* **Constitución:** `docs/constitution.md` (sincronizada con SSOT).
* **Fase actual:** `SPEC-001` implementada y validada (`48/48` pruebas xUnit en verde, `dist/` publicado). Listo para iniciar `SPEC-002` (Portada `/` en `specs/002-vista-home/`).

## Decisiones Clave Consolidadas
* **Stack:** C# / .NET 10 + Blazor WebAssembly Standalone (sin Bootstrap) + CSS nativo (`DESIGN.md`) + xUnit, compilado estático para Netlify (`netlify.toml`).
* **Dominio puro (`Tutores.Domain`):** `SiteConfig` (`P1`–`P3` y `SiteBaseUrl` configurable para futuro `.cl`), `Product`/`CatalogValidator`, `ClpFormatter` independiente del locale, `Cart` (tope `99`, `Sanitize`, `checked`) y `WhatsAppQuoteBuilder` (`Uri.EscapeDataString`, conserva carrito).
* **Alcance V1 restante:** `SPEC-002` (Home `/`), `SPEC-003` (Catálogo `/productos` + `localStorage` + WhatsApp), `SPEC-004` (Contacto `/contacto` + Netlify Forms).
* **Calidad:** Disciplina Ponytail, Anti-Slop (`ENERGY 3 / RHYTHM 3 / MOTION 2`, referencia en `docs/design-reference.jpg`) y WCAG AA.

## Errores a Evitar
* No adelantar integraciones de V2 (API, Dapper, SQL Server, pagos) dentro de V1.
* No usar *em dash* (`—`) en UI o textos generados (regla `antislop` R-02).
* En `SPEC-002`+, usar `font-size: 1.1875rem; font-weight: 700` en botones terracota (`#B85D3B`) si se requiere texto grande WCAG 2.2 AA estricto.

## Specs Activas
* `SPEC-001` (`specs/001-fundacion-y-dominio/`): **Implementada y validada** — Informe en `docs/informe-SPEC-001.html` y `.md`.
