---
name: sdd-implement
description: Implementa UNA sola tarea de una spec respetando el plan técnico, AGENTS.md y la constitución del proyecto.
---

# Skill: SDD-Implement

Guía al agente implementador en la ejecución atómica de una tarea del proyecto.

## Reglas
1. Ejecutar **solo** la tarea asignada en `specs/NNN-nombre/tasks.md` respetando `docs/constitution.md`, `AGENTS.md` y `docs/especificacion_tecnica_ia.md`.
2. Seguir las directrices de Ponytail (código limpio, conciso y sin sobre-ingeniería) cumpliendo los invariantes técnicos y de seguridad definidos en `AGENTS.md` y `docs/constitution.md`:
   - Respetar el manejo de reloj/zona horaria, transacciones atómicas, concurrencia e idempotencia acordados para el stack.
   - Mantener autorización (Anti-IDOR), protección contra inyecciones/CSRF/XSS, cifrado de datos sensibles y cero PII sin enmascarar en logs.
3. Si la tarea incluye UI, aplicar principios Anti-UI Slop, accesibilidad WCAG AA, diseño responsive e idioma configurado en `docs/constitution.md`.
4. Respetar las marcas de auditoría unificadas en el código según el lenguaje (sin sufijo de tarea), preservando intactas las marcas históricas de specs previas:
   - Estilo C/JS/TS/Java/Go/Rust/C#: `//INI SPEC-XXX` y `//FIN SPEC-XXX`
   - Estilo Python/YAML/Shell: `# INI SPEC-XXX` y `# FIN SPEC-XXX`
   - Estilo HTML/Templates: `<!-- INI SPEC-XXX -->` y `<!-- FIN SPEC-XXX -->` *(o equivalente nativo del motor de vistas definido en `AGENTS.md`)*
5. Ejecutar los comandos de build, lint/análisis estático y pruebas automatizadas declarados en `AGENTS.md`, asegurando que las pruebas referencien los IDs `RN-xx` / `TR-xx` / `CA-xx`.
6. Marcar la tarea como completada en `tasks.md` (`- [x] **Tn...**`), actualizar `MEMORY.md` si corresponde, y detenerse.
