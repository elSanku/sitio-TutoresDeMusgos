---
name: sdd-clarify
description: Audita y revisa una spec como QA para detectar ambigüedades, huecos de máquina de estados y casos límite antes del plan técnico.
---

# Skill: SDD-Clarify

Revisa la especificación funcional (`specs/<NNN-nombre>/spec.md`) contra `docs/constitution.md`, `AGENTS.md` y `docs/especificacion_tecnica_ia.md` antes de autorizar el plan técnico.

## Puntos de Control
1. **Trazabilidad e Independencia de Fase**:
   - Cobertura explícita de los IDs `RN-xx`, `TR-xx` y `CA-xx` correspondientes a la fase (`SPEC-001`…`SPEC-NNN`), verificando que no dependa de entidades, módulos o flujos de una fase posterior.
2. **Invariantes de Dominio y Máquina de Estados**:
   - Consistencia temporal (UTC vs fecha calendario local, reglas de zona horaria/DST cuando aplique).
   - Transiciones `From → To` sin estados huérfanos ni callejones sin salida; concurrencia, idempotencia y orden de bloqueos si existen recursos compartidos.
   - Impacto exacto en cálculos/redondeos, contadores, auditoría inmutable y colas/notificaciones asíncronas.
3. **Casos Límite de UI/UX, API, Seguridad y Privacidad**:
   - Estados vacíos, carga, reintentos y manejo de errores en interfaz o API.
   - Confirmación explícita para acciones sensibles y validación de permisos/propietario (Anti-IDOR).
   - Protección de datos sensibles en reposo y redacción de PII en logs (alineado con `docs/legal/`).
   - Cumplimiento del idioma definido en `docs/constitution.md`; si hay UI, contraste WCAG AA y navegación por teclado.
