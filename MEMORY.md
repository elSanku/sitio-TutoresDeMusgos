# Memoria del Proyecto (SDD) — Tutores de Musgo Sphagnum

## Estado General
* **SSOT:** `docs/especificacion_tecnica_ia.md` (v1 consolidada para stack C# / .NET 10).
* **Constitución:** `docs/constitution.md` (sincronizada con SSOT).
* **Fase actual:** **V1 MVP completada (`SPEC-001` a `SPEC-004`)**. `103/103` pruebas xUnit en verde, `dist/` publicado y vistas `/`, `/productos`, `/contacto` y 404 validadas en vivo. Listo para ajustes visuales contra Figma o despliegue a Netlify.

## Decisiones Clave Consolidadas
* **Stack:** C# / .NET 10 + Blazor WebAssembly Standalone (sin Bootstrap) + CSS nativo (`DESIGN.md`) + xUnit, compilado estático para Netlify (`netlify.toml`).
* **Dominio puro (`Tutores.Domain`):** `SiteConfig`, `Product`/`CatalogValidator`/`CatalogQueries`, `ClpFormatter`, `Cart`, `CheckoutForm`, `SantiagoCommunes`, `WhatsAppQuoteBuilder`, `ContactForm` y `WhatsAppContactBuilder`.
* **Vistas V1 (`Tutores.Web`):** `/` (`SPEC-002`), `/productos` + carrito `localStorage` + WhatsApp (`SPEC-003`), `/contacto` + Netlify Forms + respaldo WhatsApp + 404 tutor triste (`SPEC-004`).

## Errores a Evitar
* No adelantar integraciones de V2 (API, Dapper, SQL Server, pagos) dentro de V1.
* No usar *em dash* (`—`) en UI o textos generados (`antislop` R-02).
* Limpiar `dist/` antes de `dotnet publish` para evitar acumular hashes previos de `_framework`.

## Specs Activas
* `SPEC-001` (`specs/001-fundacion-y-dominio/`): **Implementada y validada** — Informe en `docs/informe-SPEC-001.html` y `.md`.
* `SPEC-002` (`specs/002-vista-home/`): **Implementada y validada** — Informe en `docs/informe-SPEC-002.html` y `.md`.
* `SPEC-003` (`specs/003-catalogo-carrito-whatsapp/`): **Implementada y validada** — Informe en `docs/informe-SPEC-003.html` y `.md`.
* `SPEC-004` (`specs/004-contacto-netlify-forms/`): **Implementada y validada** — Informe en `docs/informe-SPEC-004.html` y `.md`.
