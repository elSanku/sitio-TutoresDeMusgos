# Spec 003 — Catálogo (`/productos`), Carrito y Checkout WhatsApp (SPEC-003)

Estado: implementada
Reglas SSOT cubiertas: RN-01, RN-02, RN-03, RN-04, TR-01, TR-02, CA-01, CA-02, CA-03, P2, P4

## Contexto y objetivo
La vista `/productos` es el punto de conversión principal de la Versión 1.0. Permite al visitante explorar todas las medidas de tutores y packs promocionales, filtrar por categoría, ajustar cantidades, mantener su cotización guardada en el almacenamiento local del navegador incluso si recarga la página y enviar el pedido estructurado hacia WhatsApp sin fricción desde móvil o escritorio.

## Usuarios
* **Comprador en Santiago (Móvil / Escritorio):** Persona que revisa especificaciones técnicas (alto, diámetro, apertura de malla), arma su pedido con una o varias unidades/packs y cierra su cotización por WhatsApp.

## Historias de usuario
* **HU-1.** Como comprador, quiero ver cada tutor y pack con su fotografía, dimensiones técnicas, precio en CLP y selector de cantidad para elegir exactamente lo que necesita mi planta.
* **HU-2.** Como comprador, quiero filtrar entre todos los productos, solo tutores o solo packs para encontrar rápido lo que busco.
* **HU-3.** Como comprador que llega desde la portada eligiendo una altura, quiero ver esa tarjeta destacada al abrir `/productos`.
* **HU-4.** Como comprador en celular, quiero tener siempre a la mano el resumen de mi carrito (`Cotizar (N) · $XX.XXX`) y poder abrirlo, ajustar cantidades o vaciarlo sin perder el lugar en el catálogo.
* **HU-5.** Como comprador, quiero ingresar mi nombre, comuna (eligiendo entre comunas de Santiago u otra comuna), teléfono y notas opcionales para enviar mi pedido listo a WhatsApp.

## Requisitos funcionales (EARS)
* **RF-1 (`RN-01`, `RN-02`, `P4`):** EL SISTEMA mostrará en `/productos` el catálogo completo validado en español, presentando por cada producto su fotografía WebP, nombre, descripción corta, alto (`cm`), diámetro (`cm`), apertura de malla (`mm`), precio formateado en CLP (`$XX.XXX`), un selector de cantidad acotado entre `1` y `99` inicializado en `1` y botón `"Agregar"`; CUANDO se agregue un producto, el selector volverá a `1`, acumulará en el carrito respetando el máximo de `99` unidades por producto (informando en español si se alcanza el tope) y emitirá una confirmación accesible.
* **RF-2 (`RN-01`):** EL SISTEMA ofrecerá un filtro por categoría con tres opciones (`Todos`, `Tutores`, `Packs`) que actualice de inmediato los ítems visibles sin recargar la página; SI la lista filtrada queda vacía, mostrará un aviso claro en español.
* **RF-3 (`SPEC-002 RF-4`):** CUANDO se acceda a `/productos?destacado=<slug>`, EL SISTEMA asegurará que la categoría visible incluya el producto, resaltará visualmente la tarjeta cuyo `Slug` coincida y desplazará la vista suavemente hacia ella; SI `<slug>` no coincide con ningún producto, mostrará el catálogo completo sin error.
* **RF-4 (`RN-02`, `RN-03`, `TR-01`, `CA-01`):** EL SISTEMA hidratará el estado del carrito desde el almacenamiento local en todas las rutas (`/`, `/productos`, `/contacto`) y lo sincronizará entre la barra superior (`Cotizar (N)` —que en `/productos` abre el drawer en móvil o enfoca el panel en escritorio—), la barra inferior fija en móvil (`"Cotizar (N) · $XX.XXX"`, visible cuando haya al menos `1` unidad y sin tapar botones ni footer) y el panel único de carrito (drawer modal en móvil con bloqueo de scroll del fondo, foco gestionado, trampa de foco, cierre por botón/`Escape`/backdrop y retorno del foco; panel lateral en escritorio). Permitirá incrementar, decrementar (eliminando el ítem al bajar de `1`), quitar ítems y vaciar el carrito previa confirmación rápida en UI para evitar toques accidentales.
* **RF-5 (`RN-03`, Resiliencia de almacenamiento):** SI el almacenamiento local contiene JSON malformado, EL SISTEMA lo reiniciará limpio a carrito vacío; SI contiene ítems con productos inexistentes o cantidades `< 1`, depurará conservando los válidos; SI el almacenamiento local está deshabilitado o bloqueado, operará en memoria durante la sesión sin errores no controlados; y SI falla la carga del catálogo, conservará intacto el carrito guardado sin sobrescribirlo ni borrarlo.
* **RF-6 (`RN-02`, `RN-04`, `TR-02`, `P2`, `CA-02`):** EL SISTEMA incluirá en el panel del carrito un formulario de cierre con: `Nombre` (obligatorio), `Comuna` (selector con opción inicial inválida `"Selecciona una comuna"`, listado alfabético de comunas urbanas de Santiago y opción `"Otra comuna"` que habilita un campo de texto obligatorio; si vuelve a elegir una comuna del listado, prevalece esta y se limpia el texto manual), `Teléfono/WhatsApp` (obligatorio, mínimo `8` dígitos) y `Notas` (opcional). CUANDO el usuario confirme con carrito no vacío y datos válidos, EL SISTEMA generará el enlace `https://wa.me/...` con detalle, subtotales y total CLP, intentará abrir WhatsApp en nueva pestaña (`noopener,noreferrer`) y mostrará además un enlace directo `"Abrir WhatsApp"` como respaldo ante bloqueadores de popups, conservando el carrito intacto.
* **RF-7 (`RN-04`, `TR-02`, `CA-03`):** SI el carrito está vacío en el panel/drawer, EL SISTEMA mostrará el estado vacío en español con el envío deshabilitado; SI algún campo obligatorio es inválido (incluida `"Otra comuna"` vacía o con solo espacios), impedirá generar el enlace y mostrará mensajes claros en español junto a los campos afectados.
* **RF-8 (`RN-01`, Resiliencia de catálogo):** MIENTRAS carga el catálogo en `/productos`, EL SISTEMA mostrará un estado de carga estable; SI falla la lectura o validación del catálogo, mostrará un aviso claro en español sin provocar un error no controlado de la aplicación.

## Requisitos no funcionales
* **RNF-1 (`DESIGN.md`, `antislop`):** Respetar tokens de `DESIGN.md` (sin *em dash* `—`, texto grande WCAG AA sobre `#B85D3B`, sin `#B85D3B` en texto pequeño sobre claro) y arquitectura desacoplada para reemplazar WhatsApp por pasarela en V2.
* **RNF-2 (Mobile-First y WCAG AA):** Áreas táctiles `>= 44px` en filtros, controles `+/-`, tarjetas y botones; un único árbol DOM para el panel/drawer del carrito (sin IDs duplicados); cero desbordamiento horizontal en `360px` y `1280px`.
* **RNF-3 (Privacidad — `Ley 21.719`):** Los datos del formulario de checkout (`Nombre`, `Comuna`, `Teléfono`, `Notas`) no se persisten en almacenamiento local ni se registran en logs de consola; únicamente se usan en memoria para construir el mensaje hacia WhatsApp.

## Casos límite y Criterios de Aceptación (Given / When / Then)
* **`CA-09` (`RF-1`, `RF-2`, `RF-3`, Catálogo, filtros y destacado):** *Dado* un visitante que entra a `/productos?destacado=tutor-70-cm-mediano`, *cuando* carga el catálogo, *entonces* ve los 5 productos en CLP, la tarjeta `Tutor 70 cm (Mediano)` aparece resaltada y puede alternar entre `Todos` (5 ítems), `Tutores` (3 ítems) y `Packs` (2 ítems).
* **`CA-10` (`RF-4`, `RF-5`, `RN-02`, `RN-03`, `CA-01`, Persistencia y controles carrito):** *Dado* un usuario que agrega `2` unidades de `Tutor 70 cm (Mediano)` (`$8.990`) y `1` unidad de `Pack x2 (70 cm)` (`$15.990`), *cuando* recarga la página o navega a `/` y vuelve, *entonces* `Cotizar (3)` en la barra superior y el resumen muestran `3` unidades (`2` líneas distintas) y total `$33.970`; si el almacenamiento local contiene JSON corrupto o está bloqueado, el sistema se recupera limpio sin errores.
* **`CA-11` (`RF-6`, `RF-7`, `RN-02`, `RN-04`, `CA-02`, `CA-03`, Checkout y Comuna):** *Dado* un carrito con al menos 1 producto, *cuando* el usuario deja `"Selecciona una comuna"`, elige `"Otra comuna"` sin texto o deja `Nombre`/`Teléfono` inválido, *entonces* se bloquea el envío con mensajes en español; *cuando* completa datos válidos, *entonces* genera `https://wa.me/...` con la comuna elegida y detalle en CLP y habilita el enlace directo de respaldo.
* **`CA-12` (`RF-3`, `RF-8`, Resiliencia catálogo y slug inexistente):** *Dado* un fallo de red/JSON al cargar `/productos` o un parámetro `?destacado=inexistente`, *cuando* se renderiza la vista, *entonces* ante fallo muestra aviso en español sin error global ni borrado del carrito guardado, y ante slug inexistente muestra el catálogo completo normalmente.

## Fuera de alcance
* Formulario de contacto Netlify Forms en `/contacto` (`SPEC-004`).
* Cálculo de tarifa de envío por comuna, pagos en línea, stock en tiempo real y correos transaccionales (V2).

## Criterios de finalización (Definition of Done)
* Vista `/productos`, persistencia en almacenamiento local y checkout WhatsApp implementados según `DESIGN.md`, auditados con `antislop-ui`.
* Pruebas unitarias xUnit y compilación/publicación estática en verde (`dotnet build`, `dotnet test`, `dotnet publish`).
* Inspección en vivo con `chrome-devtools` (`360px` y `1280px`) validando flujo agregar/editar/recargar/checkout y consola limpia.
* `MEMORY.md` actualizado e informe técnico didáctico generado en `docs/informe-SPEC-003.html` y `docs/informe-SPEC-003.md`.
