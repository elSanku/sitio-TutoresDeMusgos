# Memoria del Proyecto (SDD) — Tutores de Musgo Sphagnum

## Estado General
* **SSOT:** `docs/especificacion_tecnica_ia.md` (v1 consolidada para stack C# / .NET 10).
* **Constitución:** `docs/constitution.md` (sincronizada con SSOT).
* **Fase actual:** `SPEC-003` implementada y validada (`66/66` pruebas xUnit en verde, `dist/` publicado, auditada en vivo con `chrome-devtools`). Listo para iniciar `SPEC-004` (Contacto `/contacto` + Netlify Forms).

## Decisiones Clave Consolidadas
* **Stack:** C# / .NET 10 + Blazor WebAssembly Standalone (sin Bootstrap) + CSS nativo (`DESIGN.md`) + xUnit, compilado estático para Netlify (`netlify.toml`).
* **Dominio puro (`Tutores.Domain`):** `SiteConfig`, `Product`/`CatalogValidator`/`CatalogQueries`, `ClpFormatter`, `Cart` (tope `99`, `Sanitize`, `checked`), `CheckoutForm`, `SantiagoCommunes` y `WhatsAppQuoteBuilder`.
* **Portada `/` (`SPEC-002`) y Catálogo `/productos` (`SPEC-003`):** `CatalogService` con caché, `CartStateService` + `LocalStorageCartAdapter` + `WhatsAppCheckoutGateway` (`cartInterop.js`), sincronizados con `MainLayout`.
* **Alcance V1 restante:** `SPEC-004` (Contacto `/contacto` + Netlify Forms + validación final V1).

## Errores a Evitar
* No adelantar integraciones de V2 (API, Dapper, SQL Server, pagos) dentro de V1.
* No usar *em dash* (`—`) en UI o textos generados (`antislop` R-02).
* Limpiar `dist/` antes de `dotnet publish` para evitar acumular hashes previos de `_framework`.

## Specs Activas
* `SPEC-001` (`specs/001-fundacion-y-dominio/`): **Implementada y validada** — Informe en `docs/informe-SPEC-001.html` y `.md`.
* `SPEC-002` (`specs/002-vista-home/`): **Implementada y validada** — Informe en `docs/informe-SPEC-002.html` y `.md`.
* `SPEC-003` (`specs/003-catalogo-carrito-whatsapp/`): **Implementada y validada** — Informe en `docs/informe-SPEC-003.html` y `.md`.
