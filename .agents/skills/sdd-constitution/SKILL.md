---
name: sdd-constitution
description: Revisa y mantiene la constitución del proyecto (principios innegociables en docs/especificacion_tecnica_ia.md y docs/constitution.md).
---

# Skill: SDD-Constitution

Asegura la coherencia de los principios innegociables del proyecto entre `docs/constitution.md`, `AGENTS.md` y `docs/especificacion_tecnica_ia.md`:
1. **Spec-First y Trazabilidad**: Todo cambio nace de `specs/NNN-nombre/` (`SPEC-001`…`SPEC-NNN`) referenciando `RN-xx`, `TR-xx` y `CA-xx`, sin dependencias hacia fases futuras.
2. **Idioma y Comunicación**: La interfaz, mensajes al usuario, notificaciones y documentación respetan el idioma configurado en `docs/constitution.md` (por defecto español).
3. **Stack y Reglas Técnicas Declaradas**: El stack, arquitectura modular/por capas, motor de persistencia, framework de pruebas y comandos oficiales se definen explícitamente en `AGENTS.md` y `docs/constitution.md` (no se introducen frameworks o librerías fuera de lo acordado).
4. **Invariantes de Tiempo, Concurrencia y Resiliencia**: Reloj inyectable/testeable, fechas persistidas en UTC cuando aplique, manejo determinista de zona horaria/DST, transiciones atómicas e idempotencia en tareas en segundo plano.
5. **Seguridad y Privacidad**: Protección de datos sensibles en reposo/tránsito, control de acceso (Anti-IDOR, CSRF/XSS si hay web), redacción obligatoria de PII en logs y cumplimiento del marco legal en `docs/legal/`.
6. **Calidad de Código e Interfaz**: Disciplina Ponytail (cero sobreingeniería) y, cuando exista interfaz visual, principios Anti-UI Slop y accesibilidad WCAG AA.
7. **Auditoría en Código**: Delimitación unificada con marcas `INI SPEC-XXX` y `FIN SPEC-XXX` adaptadas al comentario del lenguaje (sin sufijo `- Tn`), preservando intactas las marcas previas.
