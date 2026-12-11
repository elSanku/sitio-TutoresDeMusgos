# Tareas — SPEC-004: Contacto (`/contacto`), Netlify Forms, 404 y Validación Final V1

- [x] **T1. Generar y optimizar ilustraciones WebP (`tutor-triste-404.webp` y `tutor-feliz-exito.webp`).** RF-3, RF-6 (`CA-13`, `CA-15`)
  - Hecho cuando: existen ambos archivos `.webp` válidos en `src/Tutores.Web/wwwroot/images/`.

- [x] **T2. Implementar `ContactForm`, `WhatsAppContactBuilder` y `SiteConfig.GetInstagramUrl` en `Tutores.Domain` con pruebas xUnit.** RF-2, RF-4, RF-5, RNF-2 (`RN-05`, `CA-13`, `CA-14`)
  - Hecho cuando: `dotnet test` pasa pruebas de validación estricta (`Email`, `Teléfono` 8–15 dígitos, `Motivo` cerrado, longitudes máximas), URL Instagram normalizada y mensaje respaldo WhatsApp codificado.

- [x] **T3. Declarar formulario oculto Netlify Forms en `wwwroot/index.html` e implementar `IContactGateway` / `NetlifyContactGateway` (con detección anti-falso-positivo local/SPA).** RF-1, RF-3, RF-4, RNF-2 (`CA-04`, `CA-13`)
  - Hecho cuando: `index.html` contiene el contrato `CA-04` completo y `NetlifyContactGateway` está registrado en `Program.cs` compilando limpio.

- [x] **T4. Implementar página 404 personalizada (`NotFound.razor` + CSS en `app.css`) con tutor triste y regreso a `/`.** RF-6, RNF-1, RNF-3 (`CA-15`)
  - Hecho cuando: cualquier ruta inexistente simple o multinivel renderiza `tutor-triste-404.webp`, el mensaje sobre raíces y el botón `"Volver al inicio"` sin errores.

- [x] **T5. Implementar `Contacto.razor` (formulario, estados Enviando/Éxito con tutor feliz + hojitas animadas/Error con respaldo WhatsApp, e info directa) + CSS `SPEC-004` en `app.css`.** RF-2..RF-5, RNF-1..RNF-4 (`RN-05`, `CA-13`, `CA-14`)
  - Hecho cuando: `/contacto` funciona completo en `360px` y `1280px`, respeta `prefers-reduced-motion`, y `dotnet build`, `dotnet test` y `dotnet publish` terminan en verde.
