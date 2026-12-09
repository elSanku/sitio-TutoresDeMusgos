# Especificación Técnica Maestra y Prompt de Contexto para Agente de IA (SSOT) — [PERSONALIZAR: v1]
## [PERSONALIZAR: <Nombre del Proyecto> — Subtítulo del Sistema]

**Stack obligatorio:** [PERSONALIZAR: Lenguaje / Runtime, Framework Web o API, Motor de Base de Datos / ORM, CSS/UI (si aplica), Framework de Pruebas.]

> **Instrucción directa para el Agente de IA:** Este documento es la Fuente Única de Verdad (SSOT). No inventes reglas de negocio fuera de este documento. Implementa estrictamente las reglas identificadas (`RN-01`…`RN-xx`), la matriz de transiciones (`TR-01`…`TR-xx`), los controles de concurrencia, la seguridad y los criterios de aceptación descritos aquí. Los puntos marcados como **`[PENDIENTE Pn]`** (sección 9) tienen un valor por defecto obligatorio que debes usar sin dejar `TODO` en el código. Si aparece un caso genuinamente no cubierto, detente y consulta antes de codificar.

### Convención de Trazabilidad SDD
* **Fases / Specs (`SPEC-001`…`SPEC-NNN`):** Cada fase del Plan de Construcción (sección 8) corresponde a una carpeta `specs/NNN-nombre/`. Todo bloque implementado lleva marcas `INI SPEC-XXX` y `FIN SPEC-XXX` en el comentario del lenguaje (sin sufijo de tarea).
* **Reglas (`RN-xx`) y Transiciones (`TR-xx`):** Los planes (`plan.md`), tareas (`tasks.md`) y nombres/etiquetas de pruebas automatizadas referencian los IDs cubiertos (ej. `RN01_ValidarRegla_ComportamientoEsperado`).

### Glosario Canónico [PERSONALIZAR]

| Término | Significado exacto |
| :--- | :--- |
| **[Ejemplo: Solicitud / Orden]** | Entidad principal identificada por `id` con máquina de estados atómica. |
| **[Ejemplo: Monto base]** | Cálculo base con política explícita de precisión y redondeo. |

---

## 1. Arquitectura, Reglas Técnicas y Seguridad

### 1.1 Estructura del Proyecto [PERSONALIZAR]
* `[PERSONALIZAR: src/domain]`: Entidades, catálogos/enums, invariantes puros y validadores. Cero dependencias a BD, red o UI.
* `[PERSONALIZAR: src/application]`: Casos de uso / servicios con reloj inyectado y contratos hacia infraestructura.
* `[PERSONALIZAR: src/infrastructure]`: Persistencia/BD, transacciones y bloqueos, cifrado, integraciones externas y jobs/workers.
* `[PERSONALIZAR: src/presentation]`: Endpoints API / Vistas Web / CLI, validación de entrada, autenticación, autorización, rate limiting y estilos.
* `[PERSONALIZAR: tests/unit]`: Pruebas unitarias rápidas y deterministas.
* `[PERSONALIZAR: tests/integration]`: Pruebas de integración y concurrencia contra motor real de BD/servicios.

### 1.2 Reglas Técnicas Obligatorias [PERSONALIZAR]
* **Reloj y Zona Horaria (`[PERSONALIZAR: America/Santiago o UTC]`):** Persistir instantes en `UTC` y fechas calendario en formato fecha pura. Inyectar reloj testeable en lógica de negocio y manejar explícitamente cambios de horario (DST) al convertir hora local → `UTC`.
* **Catálogos cerrados:** Persistir estados/enums de forma explícita y validada (ej. strings legibles o constraints en BD).
* **Concurrencia y orden fijo de locks:** En operaciones sobre recursos compartidos, usar transacciones con reintentos ante fallos transitorios y adquirir bloqueos en el orden fijo: `[PERSONALIZAR: 1.º RecursoPadre → 2.º Usuario → 3.º EntidadHija]`.
* **Transiciones atómicas:** Toda transición de estado valida el estado origen esperado en la misma sentencia de actualización verificando `1` fila afectada (devolviendo conflicto `409` o saliendo idempotentemente si falla).

### 1.3 Seguridad, Control de Acceso y Privacidad
* **Autenticación y Roles:** [PERSONALIZAR: Mecanismo de auth y roles definidos, ej. `User`, `Admin`].
* **Anti-IDOR y CSRF/XSS:** Validar propietario/rol en cada endpoint o acción (`403`/`404`), proteger mutaciones web con CSRF, aplicar rate limiting en rutas sensibles y sanitizar contenido generado por usuarios.
* **Protección en reposo y Redacción PII:** Cifrar campos sensibles en reposo y enmascarar PII en logs y registros de error (alineado con `docs/legal/`).

---

## 2. Reglas de Negocio Numeradas (`RN-01` a `RN-xx`) [PERSONALIZAR]

> Reemplaza los ejemplos de abajo por las reglas reales de tu proyecto manteniendo el formato `RN-xx`.

* **`RN-01` (Identidad y roles):** [Ejemplo: Todo usuario se registra con correo único verificado, rol asignado y aceptación versionada de Términos y Privacidad.]
* **`RN-02` (Regla de negocio principal):** [Ejemplo: La creación o reserva de un recurso requiere validación transaccional sin solapamientos bajo control de concurrencia.]
* **`RN-03` (Cálculo / Tarifa / Plazo):** [Ejemplo: Todo cálculo monetario o de plazos usa la regla de redondeo definida quedando inmutable tras confirmar.]

---

## 3. Matriz Completa de Transiciones (`TR-01` a `TR-xx`) [PERSONALIZAR]

| ID | Estado Origen (`From`) | Estado Destino (`To`) | Actor | Guard / Condición obligatoria | Efectos atómicos en la misma transacción |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `TR-01` | *(Nuevo)* | `Active` | `User` | Validaciones de entrada y disponibilidad sin conflicto. | Crea entidad, registra `AuditLog` y encola notificación en `Outbox`. |
| `TR-02` | `Active` | `Cancelled` | `User` / `Admin` | `UtcNow <= CancelDeadlineUtc`, motivo obligatorio. | Libera recurso, registra `AuditLog` y encola aviso en `Outbox`. |

---

## 4. Modelo de Datos Completo (Esquema y Catálogos) [PERSONALIZAR]

### 4.1 Catálogos Cerrados
* **`[EjemploStatus]`:** `Active`, `Cancelled`, `Completed`.
* **`OutboxStatus`:** `Pending`, `Sent`, `FailedPermanent`.

### 4.2 Entidades / Tablas

| # | Entidad | Propiedades clave | Índices, cifrado e integridad |
| :-- | :--- | :--- | :--- |
| 1 | `User` | `id`, `email`, `full_name`, `role`, `accepted_terms_version`, `accepted_terms_at_utc` | Único en `email`. |
| 2 | `GlobalParameter` | `key` (PK), `value`, `updated_at_utc` | Parámetros operativos y control de ejecución diaria. |
| 3 | `[EjemploEntity]` | `id`, `owner_id`, `starts_at_utc`, `ends_at_utc`, `status`, `version` | Índice único filtrado / constraint según reglas de negocio. |
| 4 | `OutboxMessage` | `id`, `template_key`, `recipient`, `payload` (**cifrado**), `status`, `attempt_count`, `next_attempt_at_utc`, `last_error`, `created_at_utc`, `sent_at_utc` | Índice en `(next_attempt_at_utc)` filtrado por `status = 'Pending'`. |

---

## 5. Mapa de Interfaces, Rutas o Endpoints [PERSONALIZAR]

| Ruta / Comando / Vista | Actor Autorizado | Propósito y operaciones principales |
| :--- | :--- | :--- |
| `/` o `/health` | Público | Portada / estado de salud del servicio. |
| `/auth/login`, `/auth/register` | Público | Autenticación y registro con validación y rate limiting. |
| `/panel` o `/api/v1/resources` | `User` | Gestión de recursos propios (crear, listar, cancelar). |
| `/admin` | `Admin` | Administración, parámetros globales y auditoría. |

---

## 6. Jobs / Workers Asíncronos Idempotentes (si aplica) [PERSONALIZAR]

| # | Job / Worker | Cadencia | Sub-tareas idempotentes |
| :--- | :--- | :--- | :--- |
| 1 | `[OutboxAndLifecycleWorker]` | Cada **5 min** *(o evento post-commit)* | Despacho de `OutboxMessage` (máx. 5 intentos con backoff) + expiraciones atómicas. |
| 2 | `[DailyOperationsWorker]` | Tick periódico *(si `LastRunDate < TodayLocal`)* | Tareas diarias inmunes a DST + actualización de `LastRunDate`. |

---

## 7. Criterios de Aceptación Base (Given / When / Then para Pruebas Automatizadas) [PERSONALIZAR]

* **`CA-01` (`RN-02`, Concurrencia):** *Dada* una operación sobre un recurso exclusivo, *cuando* dos peticiones concurrentes intentan tomar el mismo recurso, *entonces* el mecanismo de concurrencia permite solo una operación y devuelve conflicto controlado en la segunda.

---

## 8. Plan de Construcción por Fases (`SPEC-001`…`SPEC-NNN`, sin dependencias rotas) [PERSONALIZAR]

1. **Fase 1 (`SPEC-001`) — Fundación, Datos, Identidad, Seguridad y Outbox:**
   * Alcance: Estructura base por capas/módulos, esquema inicial de BD, autenticación/autorización, reloj inyectable, cifrado de datos sensibles y mensajería/outbox base.
   * **DoD:** Migración/esquema aplica limpio en motor real; build, lint y pruebas de seguridad/outbox en verde.
2. **Fase 2 (`SPEC-002`) — [PERSONALIZAR: Módulo Principal de Negocio]:**
   * Alcance y DoD sin depender de fases posteriores.

---

## 9. Decisiones con Valor por Defecto Provisional (`[PENDIENTE Pn]`) [PERSONALIZAR]

| ID | Tema | Valor por defecto obligatorio en el MVP |
| :--- | :--- | :--- |
| `P1` | [Ejemplo: Ejecución de tareas periódicas] | Recuperación idempotente al arranque (`LastRunDate < TodayLocal`) + tick periódico. |

---

## 10. Fuera de Alcance / Diferido a v2 [PERSONALIZAR]

* [Listar explícitamente integraciones o módulos que NO entran en el MVP.]
