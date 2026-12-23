# Informe Técnico — SPEC-007: SEO Técnico, Metadatos por Ruta y Datos Estructurados

> **Propósito:** Documento didáctico que resume la implementación SEO técnica, adopción de la marca propia **El Weon de los Tutores**, Open Graph para redes/WhatsApp y marcado JSON-LD.

* **Spec de referencia:** `specs/007-seo-metadatos-y-jsonld/spec.md`
* **Estado:** Implementada y validada (`114/114` pruebas xUnit en verde)

---

## 1. Qué se implementó
1. **Marca propia y configuración (`wwwroot/appsettings.json`):**
   - Configurada la identidad **"El Weon de los Tutores"** (`@elweondelostutores`, `https://elweondelostutores.cl`).
2. **Rastreabilidad (`wwwroot/robots.txt`, `wwwroot/sitemap.xml`):**
   - `robots.txt` habilita el rastreo y enlaza `https://elweondelostutores.cl/sitemap.xml`.
   - `sitemap.xml` declara las rutas públicas `/`, `/productos` y `/contacto`.
3. **Favicon, Open Graph 1200×630 y Twitter Cards (`wwwroot/index.html`, `wwwroot/images/og-tutores.jpg`):**
   - Generada la imagen editorial `og-tutores.jpg` (`1200×630`) compatible con WhatsApp, Facebook y X.
   - Declarados `<link rel="icon">`, `<link rel="apple-touch-icon">`, `og:site_name`, `og:image:width`/`height` y `twitter:card="summary_large_image"`.
4. **Metadatos dinámicos por ruta y JSON-LD (`SeoStructuredDataBuilder.cs` + páginas `.razor`):**
   - `Home.razor`: `<PageTitle>`, `<HeadContent>` con canonical/descripción propios y JSON-LD `Store` (`LocalBusiness` en Santiago, Chile).
   - `Productos.razor`: `<HeadContent>` propio y JSON-LD `ItemList` con elementos `Product` y `Offer` en moneda `CLP` generados desde el catálogo real.
   - `Contacto.razor`: `<HeadContent>` con canonical y descripción específicos.
   - `NotFound.razor`: `<meta name="robots" content="noindex, nofollow" />` para prevenir indexación de rutas 404.

---

## 2. Verificación ejecutada
* `dotnet build --no-restore`: **0 advertencias, 0 errores**.
* `dotnet test --no-build`: **114/114 pruebas xUnit en verde** (incluidos los 6 casos nuevos en `SeoStructuredDataBuilderTests`).
