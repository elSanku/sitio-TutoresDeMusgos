---
name: sdd-validate
description: Valida una spec completa RF por RF contra el código real, compilación/lint, suite de pruebas y criterios de aceptación. Uso - /sdd-validate NNN-nombre.
---

# Skill: Validación de Spec SDD (/sdd-validate)

Usa este procedimiento para auditar y validar una spec completa una vez que todas sus tareas han sido implementadas, contrastando cada requisito contra el código real.

## Contexto de Entrada
- **Uso**: `/sdd-validate NNN-nombre`
- Spec a auditar: `specs/<NNN-nombre>/spec.md`
- Checklist de tareas: `specs/<NNN-nombre>/tasks.md`

---

## Procedimiento Obligatorio

### 1. Auditoría Requisito por Requisito (`RF-x`, `RN-xx`, `TR-xx`, `CA-xx`)
Recorre `specs/<NNN-nombre>/spec.md` y verifica cada requisito funcional y no funcional:

1. **Evidencia en Código y Trazabilidad**:
   - Indica qué archivos de código y pruebas cubren el requisito, verificando las marcas `INI SPEC-XXX` / `FIN SPEC-XXX` y pruebas nombradas/etiquetadas por `RN-xx` / `TR-xx` / `CA-xx`.
2. **Verificación de Build, Lint y Pruebas**:
   - Ejecuta los comandos de compilación/type-check, linter y suite de pruebas definidos en `AGENTS.md` y reporta su resultado real.
3. **Invariantes Técnicos y de Constitución**:
   - Cumplimiento de separación de capas/módulos, reloj/zona horaria, atomicidad y concurrencia definidos en `AGENTS.md` y `docs/constitution.md`.
   - Seguridad y privacidad: autorización (Anti-IDOR), CSRF/XSS (si hay web), protección de datos sensibles en reposo y redacción de PII en logs (alineado con `docs/legal/`).
   - Idioma y calidad visual (si hay UI): textos en el idioma definido, accesibilidad WCAG AA y diseño responsive.

---

## Regla de Oro
> **SI ALGÚN RF / RN / TR NO ESTÁ CUBIERTO O PRESENTA FALLOS, REVÉLALO CLARAMENTE**.
> **NO MODIFIQUES NI ARREGLES CÓDIGO** durante este comando: tu rol es exclusivamente auditar y reportar con honestidad técnica.

---

### 2. Evaluación de Criterios de Finalización y Veredicto
Emite un veredicto estructurado:

| Requisito / Regla | Estado | Evidencia / Test | Observación |
| :--- | :---: | :--- | :--- |
| **RF-1 (`RN-01`)** | ✅ Cumplido | `src/...` / `tests/...` | Regla verificada con test automatizado |
| **RF-2 (`TR-01`)** | ⚠️ Parcial | `src/...` | Falta test de caso límite o concurrencia |

**Veredicto Final**:
- ¿La spec cumple su Definition of Done para pasar a `Estado: implementada` y generar el informe técnico en `docs/` (`.md` y `.html` usando `docs/templates/`)?
- Si faltan puntos, entrega la lista exacta de pendientes antes del cierre.
