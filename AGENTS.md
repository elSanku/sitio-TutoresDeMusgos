# AGENTS.md — [PERSONALIZAR: <Nombre del Proyecto>]
[PERSONALIZAR: Descripción breve del sistema, propósito de negocio y stack — ej. API REST en TypeScript + PostgreSQL / App web en Next.js / Monolito modular en .NET 10 / Servicio en Python + FastAPI, con trazabilidad SDD.]

## Stack y estructura
- **Lenguaje / Runtime:** [PERSONALIZAR: ej. TypeScript 5 / Node 22 LTS, Python 3.13, .NET 10 LTS, Go 1.24, etc.]
- **Framework / UI / API:** [PERSONALIZAR: ej. FastAPI, Next.js, Razor Pages + HTMX, Express, CLI, etc.]
- **Persistencia:** [PERSONALIZAR: ej. PostgreSQL + Prisma/SQLAlchemy, SQL Server + EF Core, SQLite, sin BD, etc.]
- **Pruebas:** [PERSONALIZAR: ej. Vitest/Playwright, pytest, xUnit, go test, etc.]
- **Restricciones de stack:** [PERSONALIZAR: ej. Prohibido introducir frameworks UI o ORMs fuera de los definidos aquí salvo aprobación en `docs/constitution.md`.]
- **Arquitectura en capas / módulos:**
  - `[PERSONALIZAR: src/domain]` — Entidades, enums/catálogos cerrados, invariantes puros y validadores (cero dependencias a BD, HTTP o UI).
  - `[PERSONALIZAR: src/application]` — Casos de uso / servicios con reloj inyectado y contratos de infraestructura.
  - `[PERSONALIZAR: src/infrastructure]` — Persistencia, transacciones/bloqueos, cifrado, clientes externos y jobs/workers idempotentes.
  - `[PERSONALIZAR: src/presentation]` — Controladores/Endpoints/Rutas, validación de entrada, autenticación/autorización, rate limiting y UI (si aplica).
  - `[PERSONALIZAR: tests/unit]` — Pruebas unitarias rápidas y deterministas (reloj y dependencias externas simuladas).
  - `[PERSONALIZAR: tests/integration]` — Pruebas de integración y concurrencia contra **motor real** de BD/servicios (sin mocks que oculten restricciones reales de SQL/índices).

## Convenciones
- Toda interacción con base de datos se centraliza en la capa de infraestructura/datos usando consultas parametrizadas (cero concatenación de SQL).
- Reloj inyectable/testeable en lógica de negocio y workers (prohibido acoplar la lógica de dominio a llamadas directas al reloj del sistema cuando dificulte pruebas deterministas).
- Catálogos/estados cerrados definidos explícitamente y validados tanto en dominio como en persistencia.
- Código simple, modular y sin abstracciones especulativas (disciplina **Ponytail**); comentarios solo donde aporten contexto del porqué de negocio.
- **Marcas de auditoría unificadas:** delimitar todo bloque de código nuevo o editado con marcas `INI SPEC-XXX` y `FIN SPEC-XXX` (sin sufijo `- Tn`) según el lenguaje:
  - C/C#/JS/TS/Java/Go/Rust: `//INI SPEC-XXX` y `//FIN SPEC-XXX`
  - Python/YAML/Shell: `# INI SPEC-XXX` y `# FIN SPEC-XXX`
  - HTML/Templates: `<!-- INI SPEC-XXX -->` y `<!-- FIN SPEC-XXX -->` *(o comentario nativo del motor de vistas)*
- **Regla de auditoría en modificaciones:** en archivos preexistentes, NUNCA sobrescribir ni borrar marcas históricas (`SPEC-00X` previas); preservar el bloque original y delimitar quirúrgicamente solo las líneas modificadas con un comentario explicativo breve.
- **Idioma:** [PERSONALIZAR: Interfaz de usuario, validaciones, logs funcionales, correos y documentación 100% en **español**.]
- **Redacción obligatoria de PII en logs:** nunca registrar contraseñas, tokens, documentos de identidad completos ni números de cuenta bancaria sin enmascarar (`****1234`).

## Datos [PERSONALIZAR]
- **Identidad y configuración:** [PERSONALIZAR: ej. `User` / `Role` / `GlobalParameter`].
- **Entidades de negocio:** [PERSONALIZAR: ej. `Order`, `Reservation`, `Ticket` con control de concurrencia optimista/pesimista e índices únicos donde aplique].
- **Auditoría, mensajería y seguridad:**
  - `[PERSONALIZAR: AuditLog]` (inmutable, solo inserción).
  - `[PERSONALIZAR: Outbox / Cola asíncrona]` (para notificaciones o eventos transaccionales post-commit).
  - `[PERSONALIZAR: Cifrado en reposo]` para campos sensibles y cumplimiento normativo (`docs/legal/`).

## Sincronización, Concurrencia y Seguridad (si aplica al proyecto)
- **Zona horaria y DST (`[PERSONALIZAR: America/Santiago o UTC]`):** Persistir todo instante en `UTC` y fechas calendario puras en tipo fecha sin hora. Evaluar "hoy" local siempre convirtiendo desde `UTC`; al convertir hora local → `UTC`, manejar cambios de horario (DST) de forma explícita.
- **Jobs / Workers inmunes a DST:** Todo proceso diario periódico corre por intervalo/tick validando `LastRunDate < TodayLocal` (o estado en BD) en lugar de depender de una hora fija exacta. Cada sub-tarea corre en su propio alcance/transacción y manejo de error aislado.
- **Concurrencia y orden fijo de locks:** Si se usan transacciones con bloqueos pesimistas, adquirirlos siempre en un orden fijo documentado en `docs/especificacion_tecnica_ia.md` y usar reintentos ante fallos transitorios.
- **Transiciones atómicas e idempotencia:** Validar estado esperado en la actualización (`WHERE id = ... AND status = ...` verificando `1` fila afectada); si es `0`, devolver conflicto (`409`) o salir idempotentemente en workers.
- **Seguridad Web / API:** Validación estricta de entrada, protección CSRF en mutaciones con sesión/cookies, validación **Anti-IDOR** por propietario/rol en todo endpoint, rate limiting en rutas sensibles y sanitización XSS en contenido de usuarios.

## Forma de trabajar
- Seguir estrictamente el flujo SDD por fases (`SPEC-001`…`SPEC-NNN`): `spec.md` → `clarify` → `plan.md` → `tasks.md` → `implement` (una sola tarea por turno) → `validate`.
- No inventar reglas, estados ni tablas fuera de `docs/especificacion_tecnica_ia.md`; ante un vacío genuino, detenerse y consultar.
- Cambios pequeños y enfocados; no romper la compilación/tests ni adelantar lógica de fases futuras.
- Al terminar cada tarea, resumir qué se cambió, qué decisiones se tomaron y qué IDs (`RN-xx`, `TR-xx`, `CA-xx`) quedaron cubiertos.
- Al finalizar e implementar cada spec (antes del commit final), generar obligatoriamente el informe técnico en `docs/` en formatos `.md` y `.html` (usando `docs/templates/`), redactado de forma didáctica para desarrolladores junior.

## Memoria
- Al empezar cada sesión, lee `MEMORY.md` para conocer la fase actual y las decisiones consolidadas.
- Al terminar una tarea o fase, actualiza `MEMORY.md`: estado actual, decisiones clave y errores a evitar.
- Mantenlo breve (máximo ~50–80 líneas): resume o elimina lo que ya no aporte.
- Si algo se convierte en regla permanente, propón moverlo a `docs/constitution.md` o a `AGENTS.md`.
- No guardes nunca contraseñas reales, claves de API ni datos personales reales.

## Comandos [PERSONALIZAR]
- Compilación / Type-check: `[PERSONALIZAR: ej. npm run build / dotnet build / go build ./...]`
- Linter / Formato: `[PERSONALIZAR: ej. npm run lint / ruff check . / dotnet format --verify-no-changes]`
- Pruebas (unitarias e integración): `[PERSONALIZAR: ej. npm test / pytest / dotnet test / go test ./...]`
- Ejecución local: `[PERSONALIZAR: ej. npm run dev / uvicorn app.main:app --reload / dotnet run]`
- Migraciones de BD (si aplica): `[PERSONALIZAR: ej. npx prisma migrate dev / alembic upgrade head / dotnet ef migrations add ...]`

## Reglas
- Lee `docs/constitution.md`, `docs/especificacion_tecnica_ia.md`, `MEMORY.md` y la spec activa (`specs/NNN-*/`) antes de tocar código.

## Límites
- ✅ Siempre: seguir el stack y comandos declarados arriba, respetar separación entre capas y verificar atomicidad en transiciones de estado.
- ✅ Siempre: aplicar validación Anti-IDOR, protección de datos sensibles, redacción de PII en logs y controles CSRF/XSS cuando haya UI/API web.
- ✅ Siempre: delimitar bloques nuevos o editados con marcas `INI SPEC-XXX` / `FIN SPEC-XXX`, preservando intactas las marcas de specs anteriores.
- ✅ Siempre: actualizar `tasks.md` y `MEMORY.md` al terminar cada tarea, y generar el informe técnico `.md` y `.html` en `docs/` al cerrar cada spec.
- ⚠️ Pregunta antes: si aparece un caso no cubierto por `docs/especificacion_tecnica_ia.md` o si se requiere modificar el modelo de datos o stack acordado.
- 🚫 Nunca: introducir frameworks, ORMs o dependencias fuera del stack sin aprobación explícita.
- 🚫 Nunca: sobrescribir o borrar marcas `SPEC-00X` previas al modificar un archivo existente en una spec nueva.
- 🚫 Nunca: registrar datos sensibles/secretos sin enmascarar en logs o respuestas de error, ni silenciar excepciones en workers.

## Verificación
- Build y linter limpios sin errores usando los comandos definidos arriba.
- Suite de pruebas automatizadas en verde nombrando o etiquetando cada test con su ID (`RN-xx`, `TR-xx`, `CA-xx`), cubriendo como mínimo por cada módulo:
  1. **Unitarias:** reglas de negocio, máquina de estados, casos límite temporales/DST, cálculos/redondeos y validadores.
  2. **Integración (motor real):** persistencia real, restricciones/índices únicos, atomicidad/concurrencia y seguridad de acceso.
