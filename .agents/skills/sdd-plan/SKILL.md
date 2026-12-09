---
name: sdd-plan
description: Diseña y genera el plan técnico en specs/NNN-nombre/plan.md respetando la arquitectura, stack y pruebas definidas en AGENTS.md y docs/constitution.md.
---

# Skill: SDD-Plan

Define el diseño técnico detallado de una especificación respetando `docs/constitution.md`, `AGENTS.md` y `docs/especificacion_tecnica_ia.md`:

## Estructura del Plan Técnico
1. **Arquitectura por Capas o Módulos (según `AGENTS.md`)**:
   - Detallar los componentes/archivos nuevos o modificados respetando los límites de dependencias entre núcleo de dominio, casos de uso, infraestructura/persistencia y capa de exposición (Web/API/CLI).
   - Aplicar **Ponytail** (mínima complejidad necesaria, sin abstracciones especulativas).
2. **Modelo de Datos, Tiempo, Concurrencia y Seguridad**:
   - Cambios de esquema, migraciones, índices o contratos de datos afectados.
   - Estrategia de reloj/zona horaria, atomicidad en transiciones de estado, bloqueos/concurrencia e idempotencia en jobs/workers.
   - Autenticación, autorización (Anti-IDOR), protección CSRF/XSS (si hay UI web), rate limiting, cifrado de campos sensibles y redacción de PII en logs.
3. **Trazabilidad de Decisiones**:
   - Decisiones técnicas justificadas con su alternativa descartada y matriz de trazabilidad `RF-x` → `RN-xx` / `TR-xx` / `CA-xx`.
4. **Estrategia de Verificación y Pruebas**:
   - Pruebas unitarias (con reloj/dependencias externas controladas) y pruebas de integración reales sobre el motor de base de datos/servicios definidos en `AGENTS.md`, nombrando o etiquetando cada prueba con el ID `RN-xx` / `TR-xx` / `CA-xx`.
