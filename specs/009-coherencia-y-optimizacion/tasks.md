# Tareas - SPEC-009: Coherencia de Marca, Optimización Técnica y Preparación de Deploy

- [x] **T1. Unificar marca oficial en `Tutores.Domain`, extraer `PhoneValidator`, blindar JSON-LD contra `</script>` y actualizar tests xUnit.** RF-1, RF-2, RF-3 (`RN-03`, `RN-04`, `RN-05`, `CA-01`, `CA-02`)
  - Hecho cuando: `SiteConfig`, `WhatsAppQuoteBuilder`, `WhatsAppContactBuilder` y `SeoStructuredDataBuilder` usen las constantes `"El Wn de los Tutores"` / `"@elwndelostutores"` / `"https://elwndelostutores.cl"`, `CheckoutForm` y `ContactForm` compartan `PhoneValidator`, `SeoStructuredDataBuilder` escape `</` como `<\/`, y todos los tests xUnit (incluido `RF4_Seo_BuildCatalogJsonLd_EscapaCierreDeScriptSinInvalidarJson`) pasen en verde.

- [x] **T2. Actualizar configuración de marca, eliminar metadatos SEO duplicados en `index.html` y dinamizar marca en `AnatomyComparisonSection.razor`.** RF-1, RF-2 (`RN-05`, `RN-06`, `CA-01`, `CA-02`)
  - Hecho cuando: `appsettings.json`, `robots.txt` y `sitemap.xml` usen `El Wn de los Tutores` y `https://elwndelostutores.cl`, `index.html` no tenga *em dashes* ni etiquetas por-ruta duplicadas con `<HeadContent>` (y referencie `css/app.css?v=9`), y `AnatomyComparisonSection.razor` reemplace `"Musgo Vivo"` por `@Config.BrandName`.

- [x] **T3. Centralizar `CartJsInterop` (`Scoped`) y completar paridad de foco/`aria-required` en `CartPanel.razor` y tope de 99 en `TutorRecommenderSection.razor`.** RF-3 (`RN-03`, `RN-04`, `CA-03`)
  - Hecho cuando: exista `CartJsInterop.cs` registrado en `Program.cs` (y `cartInterop.js` soporte lectura de respaldo de la clave previa), `LocalStorageCartAdapter`, `WhatsAppCheckoutGateway`, `Productos.razor` y `CartPanel.razor` usen `CartJsInterop` sin importar `./js/cartInterop.js` por separado, `CartPanel.razor` tenga `aria-required="true"` + foco al primer campo inválido, y `TutorRecommenderSection.razor` informe cuando se alcanzó el máximo de `99` unidades.

- [x] **T4. Desacoplar estado `.is-scrolled` del header y reset de scroll hacia `MainLayout.razor`, optimizando `scrollEffects.js` y `Home.razor`.** RF-4 (`RN-06`, `CA-04`)
  - Hecho cuando: `scrollEffects.js` separe `initHeaderScroll`/`disposeHeaderScroll`/`resetWindowScroll` de `observeRevealElements`/`disposeRevealObserver`, `MainLayout.razor` mantenga `.site-header.is-scrolled` en todas las vistas y restablezca el scroll al cambiar de ruta base, y `Home.razor` no recree el `IntersectionObserver` en cada render secundario.

- [x] **T5. Preparar `netlify.toml` para `.NET 10`, limpiar mojibake/clases muertas en `app.css`, retirar `specs/001-ejemplo-base/` y actualizar `README.md`.** RF-1, RF-5 (`CA-01`)
  - Hecho cuando: `netlify.toml` limpie `dist/`, instale `.NET 10 SDK` si falta y agregue cabeceras de seguridad, `app.css` quede sin mojibake UTF-8 ni `.spec-placeholder`/`.spec-label`/`.spec-lead` preservando marcas `SPEC-001`..`SPEC-008`, no exista `specs/001-ejemplo-base/`, y `README.md` refleje `El Wn de los Tutores` y `SPEC-001`..`SPEC-009`.
