# Memoria del Proyecto (SDD) — Tutores de Musgo Sphagnum

## Estado General
* **SSOT:** `docs/especificacion_tecnica_ia.md` (v1 consolidada para stack C# / .NET 10).
* **Constitución:** `docs/constitution.md` (sincronizada con SSOT).
* **Fase actual:** **V1 MVP + Pulido UX + Consolidación + SEO + Secciones Dinámicas + Coherencia Integral (`SPEC-001` a `SPEC-009`) completados**. Marca oficial **"El Wn de los Tutores"** (`https://elwndelostutores.cl`, `@elwndelostutores`) unificada en `Tutores.Domain`, `Tutores.Web` y configuración SEO. `123/123` pruebas xUnit en verde (`0` advertencias). Listo para reemplazo de WhatsApp real y deploy a Netlify.

## Decisiones Clave Consolidadas
* **Stack:** C# / .NET 10 + Blazor WebAssembly Standalone (sin Bootstrap) + CSS nativo (`DESIGN.md`) + xUnit, compilado estático para Netlify (`netlify.toml`).
* **Dominio puro (`Tutores.Domain`):** `SiteConfig` (constantes canónicas y `ExtractDigits` compartido), `Product`/`CatalogValidator`/`CatalogQueries`, `ClpFormatter`, `Cart`, `PhoneValidator` compartido por `CheckoutForm` y `ContactForm`, `SantiagoCommunes`, `WhatsAppQuoteBuilder`, `WhatsAppContactBuilder`, `SeoStructuredDataBuilder` (escape `<\/` seguro e incl. `FAQPage`), `TutorRecommender` y `FaqCatalog`.
* **Configuración:** `SiteConfig` centralizado en `wwwroot/appsettings.json` e inyectado por DI en `Program.cs` (con fallback seguro).
* **Vistas V1 (`Tutores.Web`):** `/` (`SPEC-002` + `SPEC-005`), `/productos` (`SPEC-003` + `SPEC-005`), `/contacto` + 404 tutor triste (`SPEC-004`).

## Errores a Evitar
* No adelantar integraciones de V2 (API, Dapper, SQL Server, pagos) dentro de V1.
* No usar *em dash* (`—`) en UI o textos generados (`antislop` R-02).
* Limpiar `dist/` antes de `dotnet publish`.

## Specs Activas
* `SPEC-001` (`specs/001-fundacion-y-dominio/`): **Implementada y validada** — `docs/informe-SPEC-001.html`
* `SPEC-002` (`specs/002-vista-home/`): **Implementada y validada** — `docs/informe-SPEC-002.html`
* `SPEC-003` (`specs/003-catalogo-carrito-whatsapp/`): **Implementada y validada** — `docs/informe-SPEC-003.html`
* `SPEC-004` (`specs/004-contacto-netlify-forms/`): **Implementada y validada** — `docs/informe-SPEC-004.html`
* `SPEC-005` (`specs/005-pulido-ux-y-animaciones/`): **Implementada y validada** — `docs/informe-SPEC-005.html`
* `SPEC-006` (`specs/006-correcciones-y-pulido/`): **Implementada y validada** — `docs/informe-SPEC-006.html`
* `SPEC-007` (`specs/007-seo-metadatos-y-jsonld/`): **Implementada y validada** — `docs/informe-SPEC-007.html`
* `SPEC-008` (`specs/008-secciones-dinamicas-home/`): **Implementada y validada** — `docs/informe-SPEC-008.html`
* `SPEC-009` (`specs/009-coherencia-y-optimizacion/`): **Implementada y validada** — `docs/informe-SPEC-009.html`
