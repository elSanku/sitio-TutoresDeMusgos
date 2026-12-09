# Plantilla Universal SDD para Antigravity (`sdd-template-antigravity`)

> **Esqueleto base multi-stack para proyectos en Google Antigravity**  
> *Plantilla lista para clonar y arrancar cualquier proyecto (Backend, Web, API, CLI o Full-Stack) bajo metodología **Spec-Driven Development (SDD)**, diseño sobrio y accesible, y configuración lista para agentes, MCPs locales y cumplimiento legal.*

---

## 🌟 Acerca de esta Plantilla

Este repositorio es el punto de partida estándar para proyectos nuevos asistidos por agentes en **Google Antigravity**, evitando reescribir reglas, roles, skills y estructura documental en cada inicio:

- **SDD (Spec-Driven Development):** Flujo estructurado `Constitución → Spec → Clarificación → Plan → Tareas → Implementación → Validación`, con trazabilidad `RN-xx`, `TR-xx`, `CA-xx` y marcas `INI SPEC-XXX` / `FIN SPEC-XXX`.
- **Agnóstica del Stack:** El núcleo de agentes y skills no impone un lenguaje ni base de datos; lee tu stack, arquitectura y comandos desde [`AGENTS.md`](AGENTS.md) y [`docs/constitution.md`](docs/constitution.md).
- **Simplicidad y Código Limpio:** Mínima complejidad necesaria, cero sobreingeniería y código conciso.
- **Diseño Sobrio y Pruebas Multi-Stack:** Principios visuales accesibles (WCAG AA) y verificación automatizada adaptable a múltiples lenguajes (TypeScript, Python, Go, .NET, Java, Rust, etc.).

---

## 🤖 Agentes SDD y Modelos Gemini 4

| Agente | Archivo | Modelo Recomendado | Responsabilidad principal |
| :--- | :--- | :--- | :--- |
| **Coordinator** | `.agents/agents/coordinator.md` | **Gemini 4 Hydrogen** (`flash`) | Orquesta fases SDD, transmite contexto y actualiza `MEMORY.md`. |
| **Planner** | `.agents/agents/planner.md` | **Gemini 4 Carbon** (`pro`) | Redacta `spec.md`, `plan.md` y `tasks.md` verificando invariantes y dependencias. |
| **Implementer** | `.agents/agents/implementer.md` | **Gemini 4 Hydrogen** (`flash`) | Ejecuta **una tarea atómica** a la vez y corre build/lint/test definidos en `AGENTS.md`. |
| **Reviewer** | `.agents/agents/reviewer.md` | **Gemini 4 Carbon** (`pro`) | Audita specs (`sdd-clarify`) y valida implementación/seguridad/QA (`sdd-validate`). |

> **Tip:** Reserva **Gemini 4 Neon** (`flash_lite`) para subagentes auxiliares de solo lectura o diagnóstico rápido (ej. `/sdd-status` o búsqueda de referencias).

---

## 🔌 MCPs Locales, Hooks, Manifiestos y Reglas Modulares

- **MCPs locales al proyecto:** Puedes encapsular servidores MCP propios del proyecto dentro del plugin local [`.agents/plugins/project-mcp/`](.agents/plugins/project-mcp/):
  - [`plugin.json`](.agents/plugins/project-mcp/plugin.json) (por defecto `"disabled": true` hasta que agregues tus servidores reales).
  - [`mcp_config.json`](.agents/plugins/project-mcp/mcp_config.json) con ejemplos de transporte `stdio` (local) y `url` Streamable HTTP (remoto).
  - Nunca subas secretos reales en `mcp_config.json`; usa variables de entorno o `~/.gemini/config/mcp_config.json` para configuraciones personales.
- **Skills y Plugins externos (`skills.json` / `plugins.json`):** Permite registrar rutas compartidas o carpetas externas sin duplicar archivos en `.agents/`.
- **Hooks de ciclo de vida:** [`.agents/hooks.json`](.agents/hooks.json) incluye ejemplos deshabilitados (`"enabled": false`) para `PreToolUse` y `PostToolUse` (linters, formateadores o guardias).
- **Reglas modulares:** Si `AGENTS.md` crece demasiado (límite de `24 KB` por archivo), puedes dividir reglas por carpeta o tema en `.agents/rules/*.md`.

---

## 📂 Estructura del Repositorio

```text
sdd-template-antigravity/
├── .agents/
│   ├── agents/                       # Roles SDD (coordinator, planner, implementer, reviewer)
│   ├── plugins/
│   │   └── project-mcp/              # Plugin local para servidores MCP del proyecto
│   │       ├── plugin.json
│   │       └── mcp_config.json
│   ├── skills/                       # 10 skills SDD (spec, clarify, plan, tasks, implement, validate, etc.)
│   ├── hooks.json                    # Plantilla de hooks de ciclo de vida (deshabilitados por defecto)
│   ├── plugins.json                  # Manifiesto de plugins externos/compartidos
│   └── skills.json                   # Manifiesto de skills externas/compartidas
├── docs/
│   ├── legal/                        # Marco normativo y protección de datos (ej. Ley 21.719)
│   ├── templates/                    # Plantillas de informe técnico didáctico (.md y .html)
│   ├── constitution.md               # Principios técnicos innegociables del proyecto
│   └── especificacion_tecnica_ia.md  # Plantilla SSOT (RN-xx, TR-xx, CA-xx, entidades, rutas, jobs)
├── specs/
│   └── 001-ejemplo-base/             # Ejemplo neutro de spec.md, plan.md y tasks.md
├── AGENTS.md                         # Manual operativo para los agentes en Antigravity
├── MEMORY.md                         # Memoria corta persistente entre sesiones
├── .editorconfig                     # Estándar básico de encoding e indentación
├── .gitignore                        # Base universal + bloques comentados por lenguaje
└── README.md
```

---

## 🛠️ Cómo Iniciar un Proyecto Nuevo (5 minutos)

1. **Crear repositorio desde esta plantilla** (botón **Use this template** en GitHub o `git clone`):
   ```powershell
   git clone https://github.com/elSanku/sdd-template-antigravity.git mi-nuevo-proyecto
   cd mi-nuevo-proyecto
   ```
2. **Definir tu stack y placeholders:**
   * Busca `[PERSONALIZAR]` en [`AGENTS.md`](AGENTS.md), [`MEMORY.md`](MEMORY.md), [`docs/constitution.md`](docs/constitution.md) y [`docs/especificacion_tecnica_ia.md`](docs/especificacion_tecnica_ia.md).
   * Completa tu lenguaje, framework, motor de base de datos, arquitectura y comandos oficiales (`build`, `lint`, `test`, `run`).
   * Descomenta el bloque de tu stack en [`.gitignore`](.gitignore).
3. **Configurar MCPs y marco legal (si aplica):**
   * Si necesitas MCPs locales del proyecto, edita [`.agents/plugins/project-mcp/mcp_config.json`](.agents/plugins/project-mcp/mcp_config.json) y cambia `"disabled": false` en `plugin.json`.
   * Revisa [`docs/legal/`](docs/legal/README.md) según la normativa aplicable a tu proyecto.
4. **Completar el SSOT:** Define tus reglas (`RN-xx`), transiciones (`TR-xx`), entidades, interfaces y fases (`SPEC-001`…) en [`docs/especificacion_tecnica_ia.md`](docs/especificacion_tecnica_ia.md).
5. **Limpiar el ejemplo y arrancar SDD:**
   * Elimina o archiva `specs/001-ejemplo-base/` cuando inicies tu proyecto real.
   * Ejecuta `/sdd-spec 001-fundacion-proyecto` para redactar tu primera especificación.

---

## 👤 Autor

**Felipe Bustamante Alcavil**  
- **LinkedIn:** [felipe-bustamante-alcavil](https://linkedin.com/in/felipe-bustamante-alcavil)  
- **GitHub:** [@elSanku](https://github.com/elSanku)  
- **Email:** [felipebustamantealcavil@gmail.com](mailto:felipebustamantealcavil@gmail.com)
