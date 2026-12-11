# Plan Técnico — SPEC-002: Vista Principal (`/` - Home)

## 1. Arquitectura y Responsabilidades por Capa (según `AGENTS.md`)

1. **`src/Tutores.Domain` (Extensión mínima pura):**
   * `Entities/Product.cs` (o `CatalogQueries.cs` si conviene mantener cohesión): método puro `GetIndividualTutorsByHeight(IEnumerable<Product> products)` que filtra `Category == ProductCategory.Tutor` y ordena por `HeightCm` ascendente (`50`, `70`, `100` cm), trazable en `tests/Tutores.Domain.Tests/` (`RF-4`, `RN-01`).

2. **`src/Tutores.Web` (Recursos Gráficos, Servicios de Catálogo y UI):**
   * **Activos WebP (`wwwroot/images/`):**
     * Generar con `image-generator` (y convertir a `.webp` optimizado si es necesario con Python/Pillow o herramienta disponible) las imágenes editoriales temporales:
       * `wwwroot/images/hero-monstera-tutor.webp` (Hero principal)
       * `wwwroot/images/productos/tutor-50.webp`
       * `wwwroot/images/productos/tutor-70.webp`
       * `wwwroot/images/productos/tutor-100.webp`
       * `wwwroot/images/productos/pack-x2-70.webp`
       * `wwwroot/images/productos/pack-x3-mix.webp`
     * Todas con `aspect-ratio` explícito en CSS para evitar CLS (`RNF-3`).
   * **Servicio de Catálogo (`Services/CatalogService.cs`):**
     * Consume `data/products.json` vía `HttpClient`, deserializa con `System.Text.Json`, valida con `CatalogValidator.Validate` (`Tutores.Domain`) y devuelve un resultado tipado (`CatalogLoadResult`: `IsSuccess`, `Products`, `ErrorMessage`), capturando errores de red o JSON malformado sin propagar excepciones no controladas a `#blazor-error-ui` (`RF-5`, `CA-08`).
     * Registrado en `Program.cs` como servicio `Scoped`.
   * **Componentes Modulares en `Components/Home/` (disciplina Ponytail + `author-component`):**
     * `HeroSection.razor`: Fondo `--bg-forest` (`#112217`), línea técnica superior en texto plano (`SIN FIERRO · 100% SPHAGNUM · SANTIAGO`), `<h1>` `"Soporte vertical vivo para tus trepadoras"`, subtítulo conciso, botón CTA terracota `"Ver medidas y precios"` hacia `/productos` (`font-size: 1.1875rem; font-weight: 700` para cumplir WCAG AA texto grande sobre `#B85D3B` + hover/borde con contraste `>= 3:1` sobre `#112217`), e imagen `hero-monstera-tutor.webp` con `fetchpriority="high"`, `width`/`height` y `alt` descriptivo (`RF-1`).
     * `AnatomyComparisonSection.razor`: Lámina asimétrica sobre `--bg-canvas` (`#F6F3EC`) con diagrama técnico `<svg role="img" aria-labelledby="diagrama-titulo diagrama-desc">` (ocultando etiquetas decorativas con `aria-hidden="true"` para evitar lecturas duplicadas y usando `<title>` + `<desc>` completos) mostrando cámara *Sphagnum* sin varilla metálica, tramo inferior libre para anclaje y unión apilable; junto a tabla/lista comparativa *"Tutor común vs. Musgo Vivo"* (`RF-2`, `CA-06`).
     * `CareGuideSection.razor`: Banda sobre `--bg-surface` (`#EAE3D5`) con numerales editoriales `01` (Hidratación previa anti-hidrofobia) y `02` (Anclaje directo en sustrato) (`RF-3`).
     * `HeightPreviewSection.razor`: Escalera visual proporcional de alturas (`50 cm`, `70 cm`, `100 cm`) usando `ClpFormatter.Format`, alturas relativas proporcionales y enlaces `<a href="/productos?destacado=@tutor.Slug">` (`>= 44px` táctil). Incluye estado de carga (`skeleton` estático de altura fija sin CLS) y estado fallback limpio sin precios ni enlaces `?destacado` si `CatalogLoadResult` falla o está vacío (`RF-4`, `RF-5`, `CA-07`, `CA-08`).
   * **Estilos (`wwwroot/css/app.css`):**
     * Conservar intactas las marcas `/* INI SPEC-001 */` / `/* FIN SPEC-001 */`, ajustando el tamaño/peso de `.btn-quote` / `.btn-primary` a `1.1875rem` / `700` y contraste hover sobre `#112217` dentro de bloques delimitados con `/* INI SPEC-002 */` / `/* FIN SPEC-002 */`.
     * Agregar estilos de `HeroSection`, `AnatomyComparisonSection`, `CareGuideSection` y `HeightPreviewSection` Mobile-First (`360px` → `>= 1024px`) con transiciones CSS sutiles (`MOTION 2`) respetando `prefers-reduced-motion`.

## 2. Accesibilidad, Seguridad y Anti-Slop
* **WCAG AA:** Todo texto sobre `#B85D3B` cumple `>= 18.67px` negrita `700`; contraste gráfico del SVG `>= 3:1` (`#182A1E`, `#2F5D3A`, `#B85D3B` sobre `#FCFBF7`); sin uso de `#B85D3B` en texto pequeño sobre fondos claros; `zoom 200%` sin recortes.
* **Anti-Slop (`ENERGY 3 / RHYTHM 3 / MOTION 2`):** Cero *em dash* `—`, cero grillas de 3 tarjetas idénticas, cero gradientes genéricos ni glassmorphism.

## 3. Estrategia de Verificación
* `dotnet build` (`0` errores, `0` advertencias).
* `dotnet test` (pruebas existentes + nueva prueba `RN01_CatalogQueries_GetIndividualTutorsByHeight_*`).
* `dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist`.
* Inspección visual y funcional en vivo con `chrome-devtools` (`360x800` y `1280x800`, consola limpia, carga de imágenes, contraste y navegación).
