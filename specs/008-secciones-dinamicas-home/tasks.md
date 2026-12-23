# Tareas — SPEC-008: Nuevas Secciones Dinámicas en Home

- [x] **T1. Implementar `TutorRecommender`, `FaqCatalog` y `BuildFaqJsonLd` en `Tutores.Domain` + pruebas xUnit.** RF-1, RF-3 (`RN-02`, `RN-05`)
  - Hecho cuando: `TutorRecommenderTests` valide todas las combinaciones de especie/altura y la serialización `FAQPage` en verde.
- [x] **T2. Crear `TutorRecommenderSection.razor` con quick-add conectado a `CartStateService`.** RF-1 (`RN-03`)
  - Hecho cuando: El usuario pueda elegir especie y altura, ver el producto recomendado y agregarlo al carrito desde el Home con confirmación inline.
- [x] **T3. Crear `GrowthTimelineSection.razor` y `FaqSection.razor`.** RF-2, RF-3 (`RN-06`)
  - Hecho cuando: Existan ambos componentes accesibles sin testimonios ficticios y con las 6 preguntas frecuentes en `<details>/<summary>`.
- [x] **T4. Integrar las 3 secciones en `Home.razor`, inyectar JSON-LD `FAQPage` y agregar estilos en `app.css`.** RF-1..RF-3 (`DESIGN.md` `RHYTHM 3`)
  - Hecho cuando: `Home.razor` renderice las 3 nuevas secciones en `<main>` con estilos propios en `app.css` y JSON-LD `FAQPage` en `<HeadContent>`.
- [x] **T5. Validar `dotnet build` / `dotnet test`, actualizar `MEMORY.md` y generar informe `SPEC-008`.** RF-1..RF-3
  - Hecho cuando: Compilación y suite xUnit pasen en verde, y existan `MEMORY.md` y `docs/informe-SPEC-008.{md,html}`.
