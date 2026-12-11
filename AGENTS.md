# AGENTS.md — Sitio Web Tutores de Musgo Sphagnum

Sitio web comercial, catálogo interactivo y cotizador directo por WhatsApp para emprendimiento de tutores verticales autoportantes de musgo *Sphagnum* en Santiago, Chile. Desplegado en Netlify con trazabilidad SDD y construido en **C# / .NET 10**.

## Stack y estructura
- **Lenguaje / Runtime:** C# / .NET 10 LTS
- **Framework / UI:** **Blazor WebAssembly Standalone** (compilado a archivos estáticos para Netlify) + CSS nativo con sistema de diseño en `DESIGN.md` (sin Bootstrap ni librerías UI genéricas)
- **Persistencia:** Catálogo estático desacoplado (`wwwroot/data/products.json`) y estado de carrito en `localStorage` vía `IJSRuntime` (V1). Preparado para **ASP.NET Core Minimal API + Dapper + SQL Server/Azure SQL** en V2.
- **Formularios y Hosting:** Netlify + Netlify Forms (`data-netlify="true"`, `netlify-honeypot` declarado en `wwwroot/index.html` y enviado vía `HttpClient`)
- **Pruebas:** **xUnit** (pruebas unitarias deterministas de dominio, cálculos CLP y generación de mensajes WhatsApp)
- **Restricciones de stack:** Prohibido introducir librerías UI pesadas (MudBlazor, Radzen, Bootstrap) o dependencias fuera de las definidas aquí salvo aprobación en `docs/constitution.md`. Disciplina **Ponytail** (mínimo código posible) y **Anti-Slop** en UI/copy.
- **Arquitectura en capas / módulos (Solución `.sln`):**
  - `src/Tutores.Domain` — Entidades (`Product`, `CartItem`, `CheckoutOrder`), invariantes puros, validadores, cálculo de subtotales CLP y constructor de enlace `wa.me` (cero dependencias a Blazor, JSInterop o red).
  - `src/Tutores.Web` — Aplicación Blazor WebAssembly Standalone: vistas (`/`, `/productos`, `/contacto`), componentes accesibles (WCAG AA), adaptadores `localStorage`/WhatsApp (`Infrastructure`), `wwwroot/data/products.json` y CSS nativo (`DESIGN.md`).
  - `tests/Tutores.Domain.Tests` — Pruebas unitarias rápidas y deterministas con xUnit.

## Convenciones
- Código simple, modular y sin abstracciones especulativas (disciplina **Ponytail**); comentarios solo donde aporten contexto del porqué de negocio.
- **Marcas de auditoría unificadas:** delimitar todo bloque de código nuevo o editado con marcas `INI SPEC-XXX` y `FIN SPEC-XXX` (sin sufijo `- Tn`) según el lenguaje:
  - C# / JS: `//INI SPEC-XXX` y `//FIN SPEC-XXX`
  - CSS: `/* INI SPEC-XXX */` y `/* FIN SPEC-XXX */`
  - Razor / HTML: `<!-- INI SPEC-XXX -->` y `<!-- FIN SPEC-XXX -->`
- **Regla de auditoría en modificaciones:** en archivos preexistentes, NUNCA sobrescribir ni borrar marcas históricas (`SPEC-00X` previas); preservar el bloque original y delimitar quirúrgicamente solo las líneas modificadas.
- **Idioma:** Interfaz de usuario, validaciones, mensajes, metadatos SEO y documentación 100% en **español** (moneda CLP `$` sin decimales).
- **Seguridad Web:** Sanitización/escape estricto de datos de usuario (Razor escapa por defecto y `Uri.EscapeDataString` para WhatsApp), y protección antispam `netlify-honeypot` en formularios.

## Forma de trabajar
- **Orquestación Humano–IA (4 a 5 preguntas):** Antes de cerrar una nueva `spec.md` o tomar decisiones relevantes de diseño, negocio o arquitectura, formular al usuario **4 a 5 preguntas concretas** (con opciones recomendadas) para alinear criterios y decidir en conjunto el camino a seguir antes de avanzar.
- Seguir estrictamente el flujo SDD por fases (`SPEC-001`…`SPEC-NNN`): `spec.md` → `clarify` → `plan.md` → `tasks.md` → `implement` (una sola tarea por turno) → `validate`.
- No inventar reglas ni campos fuera de `docs/especificacion_tecnica_ia.md`; ante un vacío genuino, detenerse y consultar.
- Antes de escribir UI de producción, contar con `DESIGN.md` aprobado (regla **Anti-Slop**).
- Al terminar cada tarea, resumir qué se cambió, qué decisiones se tomaron y qué IDs (`RN-xx`, `CA-xx`) quedaron cubiertos.
- Al finalizar e implementar cada spec (antes del commit final), generar el informe técnico en `docs/` en formatos `.md` y `.html` (usando `docs/templates/`), redactado de forma didáctica.

## Memoria
- Al empezar cada sesión, lee `MEMORY.md` para conocer la fase actual y las decisiones consolidadas.
- Al terminar una tarea o fase, actualiza `MEMORY.md` (máximo ~50–80 líneas).
- No guardes nunca contraseñas reales, claves de API ni datos personales reales.

## Comandos
- Compilación: `dotnet build`
- Publicación estática (Netlify): `dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist`
- Pruebas unitarias: `dotnet test`
- Ejecución local: `dotnet run --project src/Tutores.Web/Tutores.Web.csproj`

## Reglas
- Lee `docs/constitution.md`, `docs/especificacion_tecnica_ia.md`, `MEMORY.md` y la spec activa (`specs/NNN-*/`) antes de tocar código.

## Límites
- ✅ Siempre: seguir el stack y comandos declarados arriba, respetar separación entre `Tutores.Domain` y `Tutores.Web`, aplicar enfoque Mobile-First y accesibilidad WCAG AA.
- ✅ Siempre: delimitar bloques nuevos o editados con marcas `INI SPEC-XXX` / `FIN SPEC-XXX`, preservando intactas las marcas de specs anteriores.
- ✅ Siempre: actualizar `tasks.md` y `MEMORY.md` al terminar cada tarea, y generar el informe técnico `.md` y `.html` en `docs/` al cerrar cada spec.
- ⚠️ Pregunta antes: si aparece un caso no cubierto por `docs/especificacion_tecnica_ia.md` o si se requiere modificar el modelo de datos o stack acordado.
- 🚫 Nunca: introducir librerías UI pesadas (Bootstrap, MudBlazor, etc.) o dependencias fuera del stack sin aprobación explícita.
- 🚫 Nunca: adelantar integraciones de V2 (pasarelas de pago, ASP.NET Core API, Dapper/SQL Server, control de stock) dentro de V1.
