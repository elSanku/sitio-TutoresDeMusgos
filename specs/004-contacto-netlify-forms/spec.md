# Spec 004 — Vista Contacto (`/contacto`), Netlify Forms, Página 404 y Validación Final V1 (SPEC-004)

Estado: implementada
Reglas SSOT cubiertas: RN-05, CA-04, P1, P2, P3

## Contexto y objetivo
La vista `/contacto` cierra el flujo funcional de la Versión 1.0 permitiendo a clientes con consultas generales, pedidos especiales o compras mayoristas de viveros escribir directamente sin backend propio mediante Netlify Forms, además de acceder con un clic a WhatsApp (`P2`), Instagram (`P3`) y cobertura de entregas en Santiago. Complementariamente, toda ruta inexistente mostrará una página 404 cálida y propia de la marca (`P1`) con un tutor de musgo triste para guiar al visitante de vuelta al inicio, junto con la validación final integral de V1.

## Usuarios
* **Cliente con consulta o pedido especial:** Persona que prefiere escribir por formulario o necesita medidas/cantidades personalizadas.
* **Vivero o comprador mayorista:** Negocio interesado en compras por volumen en Santiago.
* **Visitante en ruta inválida:** Persona que entra a una URL inexistente o rota.

## Historias de usuario
* **HU-1.** Como visitante, quiero enviar una consulta eligiendo el motivo (*Consulta general*, *Pedido especial* o *Compra mayorista viveros*) sin tener que abrir mi cliente de correo.
* **HU-2.** Como visitante que envía el formulario con éxito, quiero ver una confirmación amable con el tutor de musgo feliz y hojitas brotando, además de poder enviar otra consulta o seguir navegando.
* **HU-3.** Como visitante, quiero ver el botón directo a WhatsApp, el enlace a Instagram y la cobertura de entregas en Santiago en `/contacto`.
* **HU-4.** Como visitante que cae en una ruta inexistente, quiero ver un mensaje amigable con un tutor de musgo triste (*"No fue posible establecer raíces aquí"*) y un botón claro para volver al inicio (`/`).

## Requisitos funcionales (EARS)
* **RF-1 (`RN-05`, `CA-04`):** EL SISTEMA declarará en el documento HTML estático de arranque la estructura oculta requerida para el registro automático de Netlify Forms en tiempo de build (incluyendo campo antispam oculto invisible para usuarios y lectores de pantalla, y los campos de nombre, email, teléfono, motivo y mensaje).
* **RF-2 (`RN-05`):** EL SISTEMA mostrará en `/contacto` un formulario en español con: `Nombre` (obligatorio, sin solo espacios, máx. `100` caracteres), `Email` (obligatorio, formato `usuario@dominio.tld` con punto válido en dominio, máx. `150`), `Teléfono` (obligatorio, solo caracteres telefónicos válidos y entre `8` y `15` dígitos, máx. `30`), `Motivo` (selector inicializado en `"Consulta general"`, opciones cerradas: `"Consulta general"`, `"Pedido especial"`, `"Compra mayorista viveros"`) y `Mensaje` (obligatorio, sin solo espacios, máx. `1000` caracteres). SI algún campo es inválido, impedirá el envío, enfocará o anunciará el error de forma accesible y mostrará mensajes claros en español junto a los campos afectados.
* **RF-3 (`RN-05`, `P1`):** CUANDO el usuario envíe un formulario válido, EL SISTEMA pasará al estado `Enviando` (deshabilitando el botón para impedir envíos duplicados); si el campo trampa antispam contiene valor, descartará el envío en silencio sin realizar petición de red ni mostrar éxito real; SI Netlify Forms procesa el envío correctamente en segundo plano sin recargar la página, EL SISTEMA mostrará la confirmación en `/contacto` con la ilustración estática del tutor de musgo feliz acompañada de brotes de hojitas animados (desactivables según preferencia de movimiento reducido), enlace a `/` y `/productos`, y botón `"Enviar otra consulta"` para reiniciar el formulario limpio.
* **RF-4 (`RN-05`, `P1`, `P2`):** SI el envío falla por error de red, estado HTTP no exitoso, entorno local sin Netlify o respuesta HTML de la propia SPA que no corresponda al procesamiento de Netlify Forms, ENTONCES EL SISTEMA conservará los datos ingresados, mostrará un aviso amigable en español con opción `"Reintentar"` y ofrecerá un botón directo a WhatsApp (`P2`) con un mensaje prellenado y codificado de forma segura (marca `P1`, motivo, nombre, email, teléfono y mensaje).
* **RF-5 (`RN-05`, `P2`, `P3`):** EL SISTEMA mostrará junto al formulario en `/contacto` la información directa de atención: botón directo hacia WhatsApp (`P2`), enlace externo seguro hacia el perfil de Instagram normalizado desde `P3` (abierto en nueva pestaña sin acceso al contexto origen) y cobertura de entregas (`"Entregas en el Gran Santiago a coordinar por WhatsApp (próximamente envíos a regiones)"`).
* **RF-6 (`SSOT §5, §7`):** CUANDO un visitante navegue a cualquier ruta inexistente (simple o multinivel, ej. `/algo/que/no/existe`), EL SISTEMA mantendrá la barra de navegación y pie de página del sitio, mostrará una vista 404 personalizada en español con la imagen WebP del tutor de musgo con ojos tristes (cargada de forma independiente de la profundidad de la ruta), el mensaje `"No fue posible establecer raíces aquí"` y un botón principal `"Volver al inicio"` hacia `/`.

## Requisitos no funcionales
* **RNF-1 (`DESIGN.md`, `antislop`):** Respetar tokens de `DESIGN.md`, sin *em dash* `—`, sin gradientes genéricos; texto grande WCAG AA sobre el acento terracota y contraste `>= 4.5:1` en textos y mensajes de error sobre fondos claros.
* **RNF-2 (Desacoplamiento V1 → V2):** Las reglas de validación del formulario de contacto y la construcción del mensaje de respaldo WhatsApp deben residir en el dominio puro, y el envío hacia Netlify Forms detrás de una interfaz desacoplada para reemplazarla por API en V2 sin reescribir la vista.
* **RNF-3 (Accesibilidad y Movimiento):** Etiquetas asociadas a cada control, estado accesible de error y confirmación (`live region` / foco), áreas táctiles `>= 44px`, textos alternativos descriptivos en imágenes y respeto estricto de la preferencia de movimiento reducido del usuario.
* **RNF-4 (Privacidad y Seguridad — `Ley 21.719`):** Campo trampa oculto inaccesible por teclado/lectores/autocompletado; cero almacenamiento de datos personales del formulario en almacenamiento local ni en logs de consola; codificación segura en URLs de WhatsApp.

## Casos límite y Criterios de Aceptación (Given / When / Then)
* **`CA-04` (`RF-1`, `RN-05`, Contrato Netlify Forms):** *Dado* el HTML estático compilado de arranque, *cuando* se inspecciona su contenido, *entonces* contiene el formulario oculto `contacto` habilitado para Netlify Forms con campo trampa antispam y los campos `nombre`, `email`, `telefono`, `motivo` y `mensaje`.
* **`CA-13` (`RF-2`, `RF-3`, `RF-4`, Validación, estados y respaldo):** *Dado* un visitante en `/contacto`, *cuando* envía campos vacíos/espacios, email sin dominio válido o teléfono inválido, *entonces* se bloquea el envío con errores por campo en español; *cuando* recibe confirmación real de Netlify Forms, *entonces* muestra el tutor feliz con brotes y opción de nueva consulta; *cuando* falla la red o está en entorno local sin Netlify, *entonces* conserva los datos y ofrece botón `"Reintentar"` más enlace WhatsApp seguro con todos los campos codificados.
* **`CA-14` (`RF-5`, `P2`, `P3`, Información directa):** *Dado* un visitante en `/contacto`, *cuando* carga la vista en `360px` y `1280px`, *entonces* visualiza sin overflow horizontal el botón directo a WhatsApp (`P2`), el enlace seguro a Instagram (`P3` normalizado) y el texto de cobertura en el Gran Santiago.
* **`CA-15` (`RF-6`, Página 404 personalizada):** *Dado* un visitante que navega a `/ruta-inexistente` o `/nivel1/nivel2/inexistente`, *cuando* se renderiza la respuesta, *entonces* conserva la navegación del sitio, carga correctamente la imagen WebP del tutor triste, muestra el mensaje sobre raíces y ofrece `"Volver al inicio"` hacia `/`.

## Fuera de alcance
* Envío de correos transaccionales propios desde backend (Resend / Brevo) y cálculo de tarifas de despacho a regiones (V2).
* Autenticación de usuarios o panel administrativo de mensajes.

## Criterios de finalización (Definition of Done)
* Vista `/contacto`, formulario Netlify Forms, ilustraciones WebP (tutor triste 404 y tutor feliz con brotes animados CSS), información directa y página 404 implementadas según `DESIGN.md`.
* Reglas puras de contacto cubiertas con pruebas unitarias xUnit (`dotnet test` en verde), más `dotnet build` y `dotnet publish` limpios.
* Validación Final V1 con `chrome-devtools` (`360px` y `1280px`) sobre `/`, `/productos`, `/contacto` y `/nivel/inexistente` (consola limpia, contraste, cero overflow).
* `MEMORY.md` actualizado e informe técnico didáctico generado en `docs/informe-SPEC-004.html` y `docs/informe-SPEC-004.md` incluyendo guía de qué revisar en el código y por qué se tomó cada decisión.
