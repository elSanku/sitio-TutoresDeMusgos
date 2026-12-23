# Spec 006 — Correcciones Técnicas, Consolidación y Pulido Visual (SPEC-006)

Estado: implementada
Reglas SSOT cubiertas: RN-02, RN-03, RN-04, RN-05, RN-06, DESIGN.md (ENERGY 3 / RHYTHM 3 / MOTION 2)

## Contexto y objetivo
Tras la auditoría integral de código, accesibilidad y diseño visual realizada sobre `SPEC-001`–`SPEC-005`, se identificaron regresiones puntuales (contraste en `CareGuideSection` y degradado del Hero), código muerto (`.anatomy-zone-group`, slot de video sin uso), condiciones de carrera en micro-interacciones del carrito, validaciones duplicadas o inconsistentes en `CheckoutForm` vs `ContactForm`, configuración dispersa (`new SiteConfig()`) y un `<footer>` excesivamente escueto. Esta spec consolida y corrige todos estos puntos antes de avanzar a SEO (`SPEC-007`) y nuevas secciones (`SPEC-008`).

## Decisiones alineadas
* **Slot de video en `CareGuideSection`:** Se retira `ProductVideoPath` por disciplina Ponytail hasta contar con un archivo de video real.
* **Configuración (`SiteConfig`):** Se carga desde `wwwroot/appsettings.json` en `Program.cs` con fallback a valores por defecto de `SiteConfig`, manteniendo los valores referenciales actuales (`56900000000`, `@musgovivo.cl`) hasta el deploy final.
* **Limpieza CSS:** Se consolida dentro de `app.css` manteniendo intactas las marcas históricas `SPEC-001`–`SPEC-005` y delimitando los ajustes con `INI SPEC-006` / `FIN SPEC-006`.

## Requisitos funcionales (EARS)
* **RF-1 (Legibilidad Hero y Guía de Uso):** EL SISTEMA restaurará el degradado lateral izquierdo en `.hero-media::after` para proteger el contraste del titular superpuesto en escritorio, limpiará propiedades CSS huérfanas, retirará el parámetro no usado `ProductVideoPath` de `CareGuideSection` y reemplazará el *text-reveal* progresivo de `CareGuideSection` por una revelación accesible por bloque (`data-reveal`) que garantice contraste WCAG AA en todo momento.
* **RF-2 (Diagrama Anatómico interactivo bidireccional):** CUANDO el usuario pase el puntero, haga clic o navegue con teclado (`Tab`, `Enter`, `Space`) sobre cualquiera de las tres zonas del SVG anatómico (`01` Apilable, `02` *Sphagnum*, `03` Anclaje), EL SISTEMA resaltará la zona activa, atenuará las demás con `.is-dimmed` y destacará la fila correspondiente en la tabla comparativa (y viceversa).
* **RF-3 (Sincronización de carrito e input de cantidad):**
  - CUANDO el usuario agregue productos rápidamente, EL SISTEMA cancelará pulsos previos en `MainLayout` sin apagar prematuramente la animación y aplicará el pulso también en `.mobile-cart-bar` en `/productos`.
  - CUANDO el usuario ingrese texto no numérico en el selector de cantidad de `ProductCard`, EL SISTEMA restablecerá el valor visible del `<input>` al entero válido vigente sin desincronizar el DOM.
* **RF-4 (Consolidación de dominio y configuración):**
  - EL SISTEMA unificará la extracción de dígitos telefónicos en `SiteConfig.ExtractDigits`, alineará las reglas de validación de `CheckoutForm` con `ContactForm` (límites máximos de nombre/notas/teléfono y caracteres permitidos) y delegará la validación de `CartPanel` a `CheckoutForm.Validate()`.
  - EL SISTEMA cargará `SiteConfig` desde `wwwroot/appsettings.json` (con fallback seguro) e inyectará la instancia única por DI en `MainLayout`, `CartPanel` y `Contacto`.
* **RF-5 (Footer enriquecido y limpieza CSS):** EL SISTEMA incorporará en el `<footer>` accesos directos a WhatsApp, Instagram, cobertura en el Gran Santiago y horario referencial de atención, y limpiará reglas CSS muertas o duplicadas preservando intactas las marcas históricas `SPEC-001`–`SPEC-005`.

## Requisitos no funcionales
* **RNF-1:** Accesibilidad WCAG AA estricta (contraste mínimo `4.5:1` en texto normal, foco visible por teclado en SVG y controles).
* **RNF-2:** Disciplina **Ponytail** y **Anti-Slop**; `dotnet build` y `dotnet test` en verde con pruebas unitarias para las nuevas validaciones de `CheckoutForm`.

## Criterios de finalización (DoD)
* `spec.md`, `plan.md` y `tasks.md` ejecutados tarea por tarea con marcas `INI SPEC-006` / `FIN SPEC-006`.
* `dotnet build` y `dotnet test` en verde (incluyendo nuevos tests de `CheckoutForm`).
* `MEMORY.md` actualizado e informe generado en `docs/informe-SPEC-006.md` y `.html`.
