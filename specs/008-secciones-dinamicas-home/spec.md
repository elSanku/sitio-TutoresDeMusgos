# Spec 008 — Nuevas Secciones Dinámicas en Home y Conversión Rápida (SPEC-008)

Estado: implementada
Reglas SSOT cubiertas: RN-02, RN-03, RN-05, RN-06, DESIGN.md (ENERGY 3 / RHYTHM 3 / MOTION 2)

## Contexto y objetivo
Para hacer el Home (`/`) más dinámico, educativo y orientado a conversión sin obligar al usuario a navegar a `/productos` para tomar una decisión, se incorporan 3 nuevas secciones en `<main>` con ritmos visuales diferenciados (`RHYTHM 3`, sin grillas repetidas de 3 tarjetas idénticas ni testimonios ficticios).

## Decisiones alineadas
* **Recomendador interactivo (`¿Qué tutor necesita tu planta?`):** Cubre 4 especies (*Monstera*, *Philodendron*, *Potus / Epipremnum*, *Syngonium*) y 3 rangos de altura (`< 40 cm`, `40–75 cm`, `> 75 cm`), recomendando la medida o pack adecuado del catálogo con acción *quick-add* directo al carrito (`CartStateService`) y confirmación inline.
* **Evolución en 60 días (sin reseñas falsas):** Bloque descriptivo botánico (Día 01, Día 21, Día 60) que explica la diferencia entre un tutor seco y el musgo *Sphagnum* hidratado, omitiendo testimonios ficticios hasta contar con feedback real.
* **FAQ y Despacho en Santiago:** 6 preguntas frecuentes en acordeón accesible (`<details>/<summary>`) cubriendo hidratación, apilado sin desarmar, malla sin óxido, interior/exterior, despacho en Gran Santiago (24–72 hrs hábiles) y compras mayoristas para viveros, más marcado JSON-LD `FAQPage`.

## Requisitos funcionales (EARS)
* **RF-1 (Recomendador interactivo con quick-add):** CUANDO el usuario seleccione una especie y un rango de altura en el recomendador del Home, EL SISTEMA mostrará el tutor o pack recomendado con su precio en CLP y fundamento botánico; CUANDO presione "Agregar a cotización", EL SISTEMA añadirá el producto al carrito persistente y mostrará confirmación inline con enlace directo a `/productos`.
* **RF-2 (Evolución descriptiva en 60 días):** EL SISTEMA presentará una línea de tiempo botánica en tres hitos (`Día 01`, `Día 21`, `Día 60`) comparando el comportamiento sin tutor húmedo vs. con musgo *Sphagnum* hidratado, sin inventar reseñas ni fotos de clientes.
* **RF-3 (FAQ accesible y despacho en Santiago):** EL SISTEMA mostrará 6 preguntas frecuentes en formato acordeón nativo (`<details>/<summary>`) junto a un resumen de cobertura/plazos de despacho en Gran Santiago (24–72 hrs hábiles) e inyectará JSON-LD `FAQPage` en `<HeadContent>` de `/`.

## Requisitos no funcionales
* **RNF-1:** Cumplir `RHYTHM 3` de `DESIGN.md`, Mobile-First, WCAG AA y cero dependencias JS/UI externas.
* **RNF-2:** Lógica de recomendación y generación de `FAQPage` JSON-LD probadas de forma determinista con xUnit en `Tutores.Domain.Tests`.

## Criterios de finalización (DoD)
* `spec.md`, `plan.md` y `tasks.md` ejecutados con marcas `INI SPEC-008` / `FIN SPEC-008`.
* `dotnet build` y `dotnet test` en verde.
* `MEMORY.md` actualizado e informe generado en `docs/informe-SPEC-008.md` y `.html`.
