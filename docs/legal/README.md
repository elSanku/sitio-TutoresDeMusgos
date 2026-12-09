# Marco Legal y Cumplimiento (`docs/legal/`)

Esta carpeta almacena las leyes, normativas, políticas internas o lineamientos de privacidad/seguridad aplicables al proyecto para que los agentes SDD los consideren como restricciones reales durante `spec`, `clarify`, `plan`, `implement` y `validate`.

## Contenido de Referencia Incluido
* [`Ley_21719.md`](Ley_21719.md): Texto de referencia de la Ley N.º 21.719 de Protección y Tratamiento de los Datos Personales (Chile).

## Cómo Adaptar al Proyecto
1. Si tu proyecto trata datos personales en Chile, mantén `Ley_21719.md` y documenta en `docs/constitution.md` y `docs/especificacion_tecnica_ia.md` las medidas concretas exigidas (consentimiento versionado, minimización, cifrado en reposo, derecho de supresión/anonimización, redacción de PII en logs).
2. Si tu proyecto opera bajo otra jurisdicción o normativa (GDPR, HIPAA, PCI-DSS, políticas internas), añade aquí los documentos de referencia correspondientes y enlázalos en `docs/constitution.md`.
3. Si el proyecto no maneja datos personales ni requisitos normativos específicos, puedes dejar solo una nota indicando "Sin requisitos regulatorios específicos" o limpiar los archivos que no apliquen.
