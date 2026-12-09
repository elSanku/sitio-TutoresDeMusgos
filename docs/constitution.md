# Constitución del Proyecto — [PERSONALIZAR: <Nombre del Proyecto>]

Este documento establece los **principios innegociables** que rigen toda especificación (`specs/`), plan técnico, tarea e implementación. La Fuente Única de Verdad (SSOT) detallada es [`docs/especificacion_tecnica_ia.md`](especificacion_tecnica_ia.md).

## 1. Disciplina Spec-Driven Development (SDD) y Trazabilidad
* **Spec-First:** Ninguna funcionalidad o regla se codifica sin estar aprobada primero en `specs/NNN-nombre/spec.md`, alineada con las fases `SPEC-001`…`SPEC-NNN` de `docs/especificacion_tecnica_ia.md`.
* **Trazabilidad completa (`SPEC-XXX`, `RN-xx`, `TR-xx`):**
  * `spec.md` define el **QUÉ** y el **POR QUÉ** en formato EARS referenciando los IDs `RN-xx` / `TR-xx` y criterios `CA-xx`.
  * `plan.md` define el **CÓMO** según las capas/módulos definidos en [`AGENTS.md`](../AGENTS.md).
  * `tasks.md` desglosa entregas atómicas verificables sin dependencias hacia fases futuras.
  * El código delimita bloques con marcas `INI SPEC-XXX` y `FIN SPEC-XXX` (sin sufijo de tarea) y las pruebas automatizadas referencian el `RN-xx` / `TR-xx` / `CA-xx` verificado.

## 2. Idioma y Comunicación
* [PERSONALIZAR: Toda interfaz de usuario, etiquetas, validaciones, notificaciones transaccionales, especificaciones, planes y mensajes de error para el usuario deben estar íntegramente en **español**.]

## 3. Stack Tecnológico y Reglas Técnicas [PERSONALIZAR]
* **Lenguaje, Framework y UI/API:** [PERSONALIZAR: ej. TypeScript / Next.js / FastAPI / .NET 10 / Go, con prohibición explícita de introducir tecnologías fuera de este acuerdo.]
* **Datos y Concurrencia:** [PERSONALIZAR: ej. PostgreSQL / SQL Server / Motor elegido, manejo de transacciones, bloqueos o control optimista, migraciones versionadas y actualizaciones condicionales atómicas.]
* **Reloj y Pruebas Reales:** [PERSONALIZAR: Uso de reloj inyectable/controlable en tests; suite unitaria determinista + pruebas de integración contra motor real de BD/servicios.]
* **Estilos y Accesibilidad (si hay UI):** [PERSONALIZAR: Sistema de diseño/CSS acordado] respetando principios **Anti-UI Slop** y accesibilidad **WCAG AA**.
* **Jobs / Workers (si aplica):** Procesos en segundo plano idempotentes e inmunes a cambios de horario (evaluación por fecha local o estado persistido, nunca por hora exacta frágil).

## 4. Invariantes Innegociables del Dominio
* **Zona horaria y DST:** Persistencia de instantes en `UTC` y fechas calendario puras sin componente horario; conversión explícita hacia `[PERSONALIZAR: America/Santiago o UTC]` manejando horarios inválidos o ambiguos por cambio de hora.
* **[PERSONALIZAR: Invariantes de negocio]:**
  * Ej. Roles y permisos exclusivos con principio de menor privilegio.
  * Ej. Regla de redondeo monetario o cálculo determinista.
  * Ej. Outbox/cola transaccional y auditoría inmutable para acciones críticas.

## 5. Seguridad, Privacidad y Cumplimiento Legal
* **Cifrado en reposo y cero PII en logs:** Datos sensibles protegidos en tránsito y reposo; redacción obligatoria de identificadores y secretos en logs y mensajes de error.
* **Protección de Endpoints y Archivos:** Validación estricta de entrada, control de autorización **Anti-IDOR** en cada recurso, protección CSRF/XSS (cuando aplique) y política explícita de almacenamiento de archivos (validación de MIME/tamaño/origen).
* **Marco normativo:** Respetar los lineamientos legales aplicables documentados en [`docs/legal/`](legal/README.md).
