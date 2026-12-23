# Informe Técnico — SPEC-008: Nuevas Secciones Dinámicas en Home

> **Propósito:** Documento didáctico que resume las tres nuevas secciones agregadas en `<main>` de la portada (`/`) siguiendo `DESIGN.md` (`RHYTHM 3`) sin testimonios ficticios.

* **Spec de referencia:** `specs/008-secciones-dinamicas-home/spec.md`
* **Estado:** Implementada y validada (`121/121` pruebas xUnit en verde)

---

## 1. Qué se implementó
1. **Recomendador interactivo (`TutorRecommender.cs` + `TutorRecommenderSection.razor`):**
   - Selector de 4 especies (*Monstera*, *Philodendron*, *Potus / Epipremnum*, *Syngonium*) y 3 rangos de altura actual (`< 40 cm`, `40–75 cm`, `> 75 cm`).
   - Muestra el tutor o pack recomendado desde el catálogo real con precio en CLP, fundamento botánico, consejo de instalación y botón **Agregar a cotización** (*quick-add* directo a `CartStateService`) con confirmación inline y enlace a `/productos`.
2. **Evolución descriptiva en 60 días (`GrowthTimelineSection.razor`):**
   - Línea de tiempo botánica en tres hitos (**Día 01**, **Día 21**, **Día 60**) explicando la diferencia entre un tutor seco y el musgo *Sphagnum* hidratado, sin inventar reseñas ni fotografías de clientes.
3. **Preguntas Frecuentes y Despacho (`FaqCatalog.cs` + `FaqSection.razor` + `SeoStructuredDataBuilder.BuildFaqJsonLd`):**
   - Acordeón nativo accesible (`<details>/<summary>`) con 6 preguntas frecuentes (hidratación, apilado modular, malla sin óxido, interior/exterior, despacho en Gran Santiago en 24–72 hrs hábiles y pedidos mayoristas) y JSON-LD `FAQPage` inyectado en `Home.razor`.

---

## 2. Verificación ejecutada
* `dotnet build --no-restore`: **0 advertencias, 0 errores**.
* `dotnet test --no-build`: **121/121 pruebas xUnit en verde** (incluidos los 7 casos nuevos en `TutorRecommenderTests`).
