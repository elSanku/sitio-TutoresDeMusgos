# Informe Técnico — SPEC-002: Vista Principal (`/` - Home)

> **Propósito:** Documento didáctico de cierre para desarrolladores junior o semi senior que explica **qué** se construyó en la portada `/`, **cómo** se conectan los componentes Blazor con `Tutores.Domain` y **por qué** se tomaron estas decisiones visuales y técnicas.

* **Spec de referencia:** `specs/002-vista-home/spec.md`
* **Estado:** Implementada y validada
* **Reglas SSOT cubiertas:** `RN-01`, `RN-02`, `RN-06`, `P1`, `P4`, `CA-05`–`CA-08`

---

## 1. Resumen Ejecutivo (Qué Problema Resuelve)
Convierte la portada `/` en una vitrina editorial botánica que comunica en segundos la ventaja real de los tutores de musgo *Sphagnum* sin varilla metálica (cero óxido ni pudrición), enseña cómo hidratar y enterrar la base en dos pasos simples y dirige al visitante hacia `/productos` con precios reales en CLP leídos desde `products.json`.

---

## 2. Mapa de Componentes y Archivos Creados / Editados

| Capa / Módulo | Archivo | Responsabilidad |
| :--- | :--- | :--- |
| **Dominio (Consultas)** | `src/Tutores.Domain/Entities/Product.cs` (`CatalogQueries.GetIndividualTutorsByHeight`) | Filtra solo tutores individuales (`Category == Tutor`, excluye packs) y los ordena por altura ascendente (`50`, `70`, `100` cm) sin depender de `Featured`. |
| **Servicio Web** | `src/Tutores.Web/Services/CatalogService.cs`, `Program.cs` | Lee `wwwroot/data/products.json` vía `HttpClient`, valida con `CatalogValidator` y devuelve un resultado tipado (`CatalogLoadResult`) que evita caídas si el JSON falla. |
| **Activos WebP** | `src/Tutores.Web/wwwroot/images/hero-monstera-tutor.webp` + `productos/*.webp` | 6 imágenes optimizadas en formato `.webp` (entre `52 KB` y `93 KB`) listas para reemplazar por fotos reales sin cambiar código. |
| **UI · Hero** | `src/Tutores.Web/Components/Home/HeroSection.razor` | Portada sobre `#112217` con titular editorial, imagen prioritaria (`fetchpriority="high"`) y único CTA terracota (`"Ver medidas y precios"`). |
| **UI · Anatomía** | `src/Tutores.Web/Components/Home/AnatomyComparisonSection.razor` | Diagrama SVG técnico accesible (`role="img"`, `<title>`, `<desc>`, textos visuales `aria-hidden`) + tabla comparativa frente al tutor tradicional. |
| **UI · Guía de uso** | `src/Tutores.Web/Components/Home/CareGuideSection.razor` | Dos pasos numerados (`01` Hidratación anti-hidrofobia y `02` Anclaje directo en sustrato). |
| **UI · Escala de alturas** | `src/Tutores.Web/Components/Home/HeightPreviewSection.razor` | Escalera proporcional (`50 / 70 / 100 cm`) con precios CLP (`ClpFormatter`), enlaces `/productos?destacado=<slug>`, skeleton sin CLS y fallback resiliente. |
| **Estilos y Página** | `src/Tutores.Web/Pages/Home.razor`, `wwwroot/css/app.css` | Integra las 4 secciones con carga asíncrona cancelable (`IAsyncDisposable`) y diseño Mobile-First (`ENERGY 3 / RHYTHM 3 / MOTION 2`). |
| **Pruebas (xUnit)** | `tests/Tutores.Domain.Tests/CatalogValidatorTests.cs` | 3 nuevas pruebas `RN01_GetIndividualTutorsByHeight_*` (`51/51` totales en verde). |

---

## 3. Decisiones Técnicas Clave (El "Por Qué")
* **Componentes separados en `Components/Home/`:** En lugar de escribir un `Home.razor` gigante, cada banda vive en su propio componente pequeño y fácil de mantener.
* **Resiliencia en `CatalogService`:** Si `products.json` falla o viene corrupto, Blazor no muestra la barra roja de error global (`#blazor-error-ui`): la portada sigue viva y la sección de alturas ofrece un aviso en español con enlace directo a `/productos`.
* **Reglas estrictas WCAG AA en `#B85D3B`:** El contraste de blanco sobre terracota (`#B85D3B`) ronda `4.5:1`; por eso los botones terracota usan `1.1875rem` en negrita (`700`, texto grande WCAG AA) y borde claro `#F4EFE6` en hover/focus sobre `#112217`.
* **Diagrama SVG con lectura limpia:** Los lectores de pantalla leen `<title>` + `<desc>` una sola vez, mientras las etiquetas internas llevan `aria-hidden="true"` para evitar repeticiones confusas.

---

## 4. Cómo Verificar y Probar Esta Entrega
1. `dotnet build --no-restore` (`0` errores, `0` advertencias).
2. `dotnet test --no-restore --no-build` (`51/51` pruebas xUnit en verde).
3. `dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist`.
4. `dotnet run --project src/Tutores.Web/Tutores.Web.csproj` y abrir `/` en móvil y escritorio.
