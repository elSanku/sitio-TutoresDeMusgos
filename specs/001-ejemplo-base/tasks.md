# Tareas — Spec 001 (Ejemplo Base)

- [ ] **T1. Crear estructura base por capas/módulos y entidades de Dominio (`OutboxMessage`, `GlobalParameter`).** RF-1, RF-3 (`RN-01`)
  - Hecho cuando: el proyecto compila/pasa type-check sin errores y la capa de dominio no tiene dependencias externas de BD o web.
- [ ] **T2. Configurar persistencia, identidad, cifrado en reposo e índice filtrado de `OutboxMessage`.** RF-1, RNF-2 (`RN-01`)
  - Hecho cuando: la migración/esquema inicial aplica sobre el motor real y la prueba de cifrado de `payload` pasa en integración.
- [ ] **T3. Implementar flujo de registro con validación, rate limiting, seguridad web/API y encolado en `OutboxMessage`.** RF-1, RF-2, RNF-1, RNF-3 (`RN-01`)
  - Hecho cuando: registro válido crea usuario + outbox en una transacción y correo duplicado devuelve error controlado.
- [ ] **T4. Implementar `OutboxWorker` con reloj inyectable, backoff exponencial y pruebas automatizadas.** RF-3 (`CA-01`)
  - Hecho cuando: build, linter y pruebas unitarias + integración en verde (`CA-01`).
