# Tareas — SPEC-002: Vista Principal (`/` - Home)

- [x] **T1. Generar y optimizar recursos gráficos WebP (`hero-monstera-tutor.webp` y catálogo `products/*.webp`).** RF-6 (`RN-01`, `SSOT §1.2`)
  - Hecho cuando: existen los 6 archivos `.webp` en `src/Tutores.Web/wwwroot/images/` (incluyendo `productos/tutor-50.webp`, `tutor-70.webp`, `tutor-100.webp`, `pack-x2-70.webp`, `pack-x3-mix.webp`) y coinciden con las rutas de `products.json`.

- [x] **T2. Agregar consulta pura `GetIndividualTutorsByHeight` en `Tutores.Domain` con pruebas xUnit y crear `CatalogService` resiliente en `Tutores.Web`.** RF-4, RF-5 (`RN-01`, `RN-02`, `CA-07`, `CA-08`)
  - Hecho cuando: `dotnet test` pasa las pruebas `RN01_GetIndividualTutorsByHeight_*` y `CatalogService` maneja lectura, validación con `CatalogValidator` y errores HTTP/JSON sin lanzar excepciones no controladas.

- [x] **T3. Implementar `HeroSection.razor` y actualizar contraste WCAG AA de botones terracota en `app.css`.** RF-1, RNF-1, RNF-2 (`RN-06`, `CA-05`)
  - Hecho cuando: `/` muestra el Hero sobre `#112217` con titular `"Soporte vertical vivo para tus trepadoras"`, imagen Hero prioritaria, CTA terracota `>= 18.67px` negrita hacia `/productos` y `dotnet build` compila limpio.

- [x] **T4. Implementar `AnatomyComparisonSection.razor` (diagrama SVG accesible + comparativa) y `CareGuideSection.razor` (`01` / `02`).** RF-2, RF-3, RNF-2 (`RN-06`, `CA-06`)
  - Hecho cuando: `/` renderiza el SVG técnico (`role="img"`, `<title>`, `<desc>`, contraste `>= 3:1`), la comparativa frente al tutor común y los 2 pasos de hidratación/anclaje sin overflow en `360px` ni al `200%` de zoom.

- [x] **T5. Implementar `HeightPreviewSection.razor` (escala proporcional `50/70/100 cm`, carga y fallback) e integrar las 4 secciones en `Home.razor` + CSS completo en `app.css`.** RF-4, RF-5, RNF-1..RNF-3 (`CA-07`, `CA-08`)
  - Hecho cuando: `Home.razor` integra las 4 secciones, muestra precios CLP dinámicos con enlaces `/productos?destacado=<slug>`, degrada limpio ante fallos, y `dotnet build`, `dotnet test` y `dotnet publish` terminan en verde.
