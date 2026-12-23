# Plan Técnico — SPEC-008: Nuevas Secciones Dinámicas en Home

## 1. Arquitectura y responsabilidades por capa
* **`Tutores.Domain`:**
  - `Recommendations/TutorRecommender.cs`: `PlantSpecies` (`Monstera`, `Philodendron`, `Potus`, `Syngonium`), `PlantHeightRange` (`Under40Cm`, `From40To75Cm`, `Over75Cm`), y método puro `Recommend(PlantSpecies, PlantHeightRange, IEnumerable<Product>?)` que resuelve el `Product` real del catálogo (`tutor-50`, `tutor-70`, `tutor-100` o `pack-x2-70` para trepadoras vigorosas >75 cm) y entrega una explicación botánica en español.
  - `Seo/FaqCatalog.cs` + `SeoStructuredDataBuilder.BuildFaqJsonLd(IEnumerable<FaqItem>)`: Catálogo de 6 preguntas frecuentes y serializador JSON-LD `FAQPage`.
* **`Tutores.Web`:**
  - `Components/Home/TutorRecommenderSection.razor`: Layout split asimétrico (controles de especie/altura a la izquierda, resultado recomendado + precio CLP + botón *quick-add* conectado a `CartStateService` + feedback inline a la derecha).
  - `Components/Home/GrowthTimelineSection.razor`: Línea de tiempo descriptiva en 3 hitos (`Día 01`, `Día 21`, `Día 60`) comparando soporte seco vs. *Sphagnum* hidratado.
  - `Components/Home/FaqSection.razor`: Banda editorial con resumen de despacho (Gran Santiago, 24–72 hrs hábiles) a la izquierda y acordeón `<details>/<summary>` de 6 preguntas a la derecha.
  - `Pages/Home.razor`: Pasar el catálogo completo a `TutorRecommenderSection`, integrar las 3 secciones en `<main>` e inyectar el script JSON-LD `FAQPage` en `<HeadContent>`.
  - `wwwroot/css/app.css`: Estilos diferenciados por sección (`RHYTHM 3`) usando los tokens de `DESIGN.md` (`--bg-forest`, `--bg-canvas`, `--bg-surface`, `--bg-card`, `--accent-terracota`).
* **`Tutores.Domain.Tests`:**
  - `TutorRecommenderTests.cs`: Pruebas de recomendación por especie/altura, fallback ante catálogo parcial y JSON-LD `FAQPage`.

## 2. Estrategia de verificación
* `dotnet build --no-restore`
* `dotnet test --no-build`
