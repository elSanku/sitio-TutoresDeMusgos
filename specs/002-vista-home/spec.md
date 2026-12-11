# Spec 002 — Vista Principal (`/` - Home) (SPEC-002)

Estado: implementada
Reglas SSOT cubiertas: RN-01, RN-02, RN-06, P1, P4

## Contexto y objetivo
La portada (`/`) es la puerta de entrada principal del tráfico móvil proveniente de redes sociales (Instagram) en Santiago. Su objetivo es comunicar de forma inmediata la propuesta de valor de la marca (`P1`) sobre tutores de musgo *Sphagnum* sin varilla metálica, educar brevemente sobre su hidratación e instalación y dirigir al visitante hacia el catálogo (`/productos`) siguiendo la identidad visual editorial aprobada en `DESIGN.md` y `docs/design-reference.jpg`.

## Usuarios
* **Visitante desde redes sociales (Móvil / Escritorio):** Persona que llega buscando mejorar el crecimiento de sus aráceas (*Monstera, Philodendron, Epipremnum/Potus, Syngonium*) y necesita entender rápido por qué este tutor es superior al tradicional y cuánto cuesta.

## Historias de usuario
* **HU-1.** Como visitante, quiero ver el producto en uso real con una planta trepadora y un llamado claro a la acción para explorar medidas y precios sin perder tiempo.
* **HU-2.** Como visitante, quiero entender visualmente la anatomía del tutor (malla rígida sin fierro, tramo libre de anclaje y módulo apilable) y compararlo con un tutor común de madera o metal.
* **HU-3.** Como comprador potencial, quiero saber cómo hidratar el musgo *Sphagnum* (evitando hidrofobia) y cómo enterrar la base en mi maceta antes de comprar.
* **HU-4.** Como comprador potencial, quiero comparar de un vistazo las alturas disponibles (`50`, `70` y `100` cm) con sus precios en CLP y saltar al catálogo con la medida seleccionada en la ruta.

## Requisitos funcionales (EARS)
* **RF-1 (`RN-06`, `P1`, `DESIGN.md`):** EL SISTEMA mostrará en `/` una sección Hero sobre el fondo verde selva definido en `DESIGN.md` con el titular principal `"Soporte vertical vivo para tus trepadoras"`, subtítulo breve destacando estructura rígida sin varilla metálica y retención hídrica real para aráceas, línea técnica contextual en texto plano (sin insignia/píldora decorativa sobre el titular), fotografía editorial de una trepadora en tutor *Sphagnum* y un único CTA principal (`"Ver medidas y precios"`) que navega a `/productos`.
* **RF-2 (`RN-06`):** EL SISTEMA presentará una lámina anatómica asimétrica con un diagrama técnico vectorial accesible del tutor (identificando la cámara superior de musgo *Sphagnum* sin fierro, el tramo inferior libre de musgo para anclaje en sustrato y la capacidad de apilar extensiones) junto a una comparativa directa frente al tutor tradicional de fierro o madera (óxido, pudrición y estabilidad), con equivalencia textual completa para lectores de pantalla.
* **RF-3 (`RN-06`):** EL SISTEMA incluirá una guía breve de uso y cuidado en dos pasos numerados (`01` Hidratación previa para evitar hidrofobia del musgo seco y `02` Anclaje directo del tramo inferior en el sustrato de la maceta).
* **RF-4 (`RN-01`, `RN-02`, `P4`):** EL SISTEMA mostrará una vista previa proporcional de los tutores individuales (`categoría = tutor`, ordenados por altura ascendente: `50 cm`, `70 cm`, `100 cm`) obtenidos desde el catálogo en CLP formateados (`$6.990`, `$8.990`, `$11.990`); CUANDO el visitante seleccione una medida, EL SISTEMA navegará a `/productos?destacado=<slug>`.
* **RF-5 (`RN-01`, `RN-02`):** MIENTRAS se carga el catálogo en `/`, EL SISTEMA mostrará un estado de carga estable que evite saltos visuales; SI falla la lectura, la validación del catálogo o faltan medidas de tutores individuales, ENTONCES EL SISTEMA mantendrá operativas las demás secciones de `/`, omitirá precios y enlaces `?destacado=...`, y mostrará un aviso claro en español con enlace directo a `/productos`.
* **RF-6 (`RN-01`, `SSOT §1.2`):** EL SISTEMA dispondrá de recursos gráficos en formato WebP para la imagen principal del Hero y para todos los ítems definidos en el catálogo inicial (`50`, `70`, `100` cm y packs), generados temporalmente con aprobación del usuario y listos para ser reemplazados por fotografías reales sin alterar componentes ni contratos, degradando limpiamente si una imagen falla al cargar.

## Requisitos no funcionales
* **RNF-1 (`DESIGN.md`, `antislop`):** Cumplir el dial `ENERGY 3 / RHYTHM 3 / MOTION 2` (secciones con composición variada, sin grillas de 3 tarjetas clónicas, sin *em dash* `—`, sin gradientes neón ni glassmorphism) y la referencia visual `docs/design-reference.jpg`.
* **RNF-2 (Mobile-First y WCAG AA):** Diseño responsive desde móviles estrechos hasta escritorio sin desbordamiento horizontal ni pérdida de legibilidad al escalar texto al `200%`; áreas táctiles `>= 44px`; contraste gráfico `>= 3:1` en diagrama y estados de interacción/hover/foco; todo texto sobre el acento terracota (`#B85D3B`) debe cumplir el umbral estricto de texto grande WCAG AA (`>= 18.67px` en negrita o `>= 24px` normal), prohibiendo el uso de `#B85D3B` para texto pequeño sobre fondos claros.
* **RNF-3 (Rendimiento y SEO):** Prioridad de carga sin desplazamiento de diseño en la imagen Hero (proporción reservada), carga diferida en imágenes secundarias y cero errores en consola del navegador.

## Casos límite y Criterios de Aceptación (Given / When / Then)
* **`CA-05` (`RF-1`, `RF-6`, Hero y CTA):** *Dado* un visitante en `/`, *cuando* carga la página en móvil (`360px`) y escritorio (`1280px`), *entonces* ve el titular `"Soporte vertical vivo para tus trepadoras"`, la imagen Hero cargada correctamente con `alt` descriptivo, sin desbordamiento horizontal, con foco visible navegable por teclado y el CTA `"Ver medidas y precios"` navegando a `/productos`.
* **`CA-06` (`RF-2`, `RF-3`, Educación y Diferenciadores):** *Dado* un visitante en `/`, *cuando* recorre la página en `360px`, `1280px` y con zoom `200%`, *entonces* visualiza sin recortes el diagrama anatómico accesible (con contraste gráfico `>= 3:1` y sin lecturas duplicadas en lector de pantalla), la comparativa sin óxido/pudrición y los 2 pasos de hidratación e instalación.
* **`CA-07` (`RF-4`, Vista previa catálogo):** *Dado* el catálogo válido cargado en `/`, *cuando* se muestran las alturas `50 cm`, `70 cm` y `100 cm` con sus precios CLP formateados (`$6.990`, `$8.990`, `$11.990`) y el visitante hace clic en una de ellas, *entonces* navega a `/productos?destacado=<slug>` sin errores 404.
* **`CA-08` (`RF-5`, `RN-01`, `RN-02`, Resiliencia de carga):** *Dado* un fallo de red, JSON corrupto, catálogo inválido o ausencia de tutores individuales al cargar `/`, *cuando* se renderiza la sección de vista previa, *entonces* la portada sigue operativa sin barra de error global, no muestra precios falsos ni enlaces `?destacado` rotos y ofrece un mensaje claro en español con enlace directo a `/productos`.

## Fuera de alcance
* Consumo y resaltado visual del parámetro `?destacado=<slug>` dentro de `/productos`, filtros, selector de cantidad, persistencia `localStorage` del carrito y checkout WhatsApp (`SPEC-003`).
* Formulario de contacto Netlify Forms (`SPEC-004`).
* Reseñas dinámicas de clientes, blog o integración con backend/API (V2).

## Criterios de finalización (Definition of Done)
* Vista `/` implementada según `DESIGN.md` y `docs/design-reference.jpg`, auditada con `antislop-ui`.
* Compilación limpia (`dotnet build`), pruebas unitarias en verde (`dotnet test`) y publicación estática (`dotnet publish`).
* Inspección visual en vivo con `chrome-devtools` (`360px` y `1280px`) verificando contraste, ausencia de overflow horizontal, carga de imágenes y consola limpia.
* `MEMORY.md` actualizado e informe técnico didáctico generado en `docs/informe-SPEC-002.html` y `docs/informe-SPEC-002.md`.
