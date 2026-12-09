# Plan Técnico — Spec 001 (Ejemplo Base)

> **Plantilla de referencia:** Muestra cómo bajar un `spec.md` a una arquitectura modular/por capas sin invadir `spec.md` con detalles de implementación. Adapta los nombres de carpetas y librerías al stack definido en `AGENTS.md`.

## 1. Arquitectura por Capas / Módulos
* **Dominio (`src/domain`):** Entidad `OutboxMessage`, enum/catálogo `OutboxStatus` (`Pending`, `Sent`, `FailedPermanent`), entidad `GlobalParameter` y utilidades puras de redacción de PII.
* **Aplicación (`src/application`):** Contratos `IEmailSender` y `ISensitiveDataProtector`, caso de uso de registro y servicio de encolado usando reloj inyectado.
* **Infraestructura (`src/infrastructure`):** Repositorio/contexto de BD sobre el motor real definido en `AGENTS.md`, cifrado en reposo de `payload`, ejecución transaccional con reintentos y worker idempotente (`OutboxWorker`).
* **Presentación / API (`src/presentation`):** Rutas `/auth/register` y `/auth/login`, validación de entrada, rate limiting, protección CSRF/XSS (si hay UI web) y estilos accesibles.

## 2. Modelo de Datos, Tiempo y Concurrencia
* Persistencia estricta de instantes en `UTC` mediante reloj inyectable.
* Índice en `OutboxMessage (next_attempt_at_utc)` filtrado por `status = 'Pending'`.
* Despacho idempotente mediante actualización condicional atómica verificando `1` fila afectada (`WHERE id = ... AND status = 'Pending'`).

## 3. Trazabilidad de Decisiones
* **Outbox transaccional en BD vs envío directo en la petición:** Se elige `OutboxMessage` en la misma transacción para cubrir `RF-1` y `CA-01` sin bloquear al usuario ni perder notificaciones ante caídas del proveedor externo.

## 4. Estrategia de Verificación y Pruebas
* **Pruebas Unitarias:** `OutboxPolicyTests` con reloj controlado verificando backoff exponencial y paso a `FailedPermanent` al 5.º fallo (`RF-3`).
* **Pruebas de Integración (motor real):** `OutboxAndIdentityIntegrationTests` verificando cifrado en reposo de `payload`, atomicidad de actualización y migración/esquema (`CA-01`).
