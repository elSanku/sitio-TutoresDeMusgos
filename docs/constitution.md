# Constitución del Proyecto — Tutores de Musgo Sphagnum

Este documento establece los **principios innegociables** que rigen toda especificación (`specs/`), plan técnico, tarea e implementación. La Fuente Única de Verdad (SSOT) detallada es [`docs/especificacion_tecnica_ia.md`](especificacion_tecnica_ia.md).

## 1. Disciplina Spec-Driven Development (SDD) y Trazabilidad
* **Spec-First:** Ninguna funcionalidad o regla se codifica sin estar aprobada primero en `specs/NNN-nombre/spec.md`, alineada con las fases `SPEC-001`…`SPEC-NNN` de `docs/especificacion_tecnica_ia.md`.
* **Trazabilidad completa (`SPEC-XXX`, `RN-xx`, `CA-xx`):**
  * `spec.md` define el **QUÉ** y el **POR QUÉ** en formato EARS referenciando los IDs `RN-xx` y criterios `CA-xx`.
  * `plan.md` define el **CÓMO** según las capas/módulos definidos en [`AGENTS.md`](../AGENTS.md).
  * `tasks.md` desglosa entregas atómicas verificables sin dependencias hacia fases futuras.
  * El código delimita bloques con marcas `INI SPEC-XXX` y `FIN SPEC-XXX` (sin sufijo de tarea) y las pruebas automatizadas referencian el `RN-xx` / `CA-xx` verificado.

## 2. Idioma y Comunicación
* Toda interfaz de usuario, etiquetas, validaciones, copywriting, metadatos SEO, especificaciones, planes y mensajes de error para el usuario deben estar íntegramente en **español** (contexto comercial de Chile, precios en CLP `$`).

## 3. Stack Tecnológico y Reglas Técnicas
* **Lenguaje, Framework y UI:** C# / .NET 10 LTS + **Blazor WebAssembly Standalone** (compilación estática para Netlify) + CSS nativo con tokens propios. Prohibido introducir librerías UI genéricas (Bootstrap, MudBlazor, etc.) sin aprobación explícita.
* **Datos y Desacoplamiento (Preparado para V2):** Catálogo de productos en `wwwroot/data/products.json` y lógica de dominio en `Tutores.Domain` totalmente desacoplados de Blazor e infraestructura (`localStorage` en V1), de modo que en V2 pueda agregarse `Tutores.Api` (ASP.NET Core + Dapper + SQL Server) compartiendo `Tutores.Domain`.
* **Pruebas:** Suite unitaria determinista con **xUnit** sobre `Tutores.Domain` (cálculos CLP, validaciones y generación de mensaje WhatsApp) y verificación de compilación/publicación estática.
* **Estilos, Diseño y Accesibilidad:** Dirección visual documentada en `DESIGN.md` antes de implementar vistas de producción, respetando principios **Anti-Slop**, enfoque **Mobile-First** (>80% tráfico móvil) y accesibilidad **WCAG AA**.

## 4. Invariantes Innegociables del Dominio
* **Precios en CLP:** Todos los precios y subtotales se expresan y calculan en pesos chilenos enteros (`int`/`decimal` entero sin decimales ni redondeos ambiguos).
* **Cantidades válidas:** Un ítem en el carrito siempre tiene cantidad entera `>= 1`.
* **Alcance V1 vs V2:** V1 opera 100% estático en Netlify (cierre vía WhatsApp y contacto vía Netlify Forms). Ninguna feature de V2 (API, Dapper, SQL Server, pasarela de pagos) se adelanta a V1.
* **Zona horaria:** Referencia local `America/Santiago` para futuras operaciones con fecha/hora en V2.

## 5. Seguridad, Privacidad y Cumplimiento Legal
* **Cero PII innecesaria en cliente/servidor:** En V1 los datos del cotizador se usan solo para construir el mensaje hacia WhatsApp sin persistirse en bases de datos propias.
* **Protección de Formularios y XSS:** Escape automático de Razor y codificación explícita con `Uri.EscapeDataString` al interpolar en URLs `wa.me`, más protección antispam (`netlify-honeypot`) en Netlify Forms.
* **Marco normativo:** Respetar los lineamientos legales aplicables documentados en [`docs/legal/`](legal/README.md).
