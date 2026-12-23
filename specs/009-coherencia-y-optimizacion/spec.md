# Spec 009 - Coherencia de Marca, Optimización Técnica y Preparación de Deploy (SPEC-009)

Estado: implementada
Reglas SSOT cubiertas: RN-02, RN-03, RN-04, RN-05, RN-06, CA-02, CA-03, DESIGN.md

## Contexto y objetivo
Tras auditar de extremo a extremo el código resultante de `SPEC-001` a `SPEC-008`, se detectaron cinco grupos de incoherencias técnicas y de identidad:
1. Coexistencia de tres nombres de marca distintos (`"El Weon de los Tutores"`, `"Musgo Vivo"` y el nombre oficial definitivo **"El Wn de los Tutores"**) entre configuración, fallbacks de dominio, componentes de portada y documentación.
2. Duplicación de etiquetas SEO (`canonical`, `description`, `og:*`, `twitter:*`) en el DOM vivo porque `HeadOutlet` (`head::after`) agrega `<HeadContent>` sin remover las etiquetas estáticas de `wwwroot/index.html`, además de falta de escape de `</` en bloques JSON-LD y un *em dash* residual en `index.html`.
3. Estado `.is-scrolled` del header sticky acoplado únicamente a `Home.razor`, quedando pegado al cambiar de ruta o inactivo al hacer scroll en `/productos` y `/contacto`, junto con ausencia de reset de scroll al navegar entre vistas.
4. Importación y liberación duplicada 4 veces del módulo `./js/cartInterop.js`, validación telefónica duplicada entre `CheckoutForm` y `ContactForm`, falta de `aria-required`/foco al primer error en `CartPanel.razor` y mensaje inexacto al alcanzar el tope de `99` unidades desde `TutorRecommenderSection.razor`.
5. Comando de build en `netlify.toml` sin provisión de `.NET 10 SDK` ni limpieza de `dist/`, comentarios con mojibake UTF-8 y selectores huérfanos en `app.css`, `README.md` desactualizado y carpeta residual `specs/001-ejemplo-base/`.

## Usuarios
- Visitante comprador o vivero que navega entre `/`, `/productos` y `/contacto` en móvil o escritorio.
- Motores de búsqueda y previsualizadores sociales (Googlebot, WhatsApp, Instagram).
- Desarrollador / mantenedor que despliega el sitio estático en Netlify.

## Historias de usuario
- HU-1. Como visitante, quiero ver una identidad comercial uniforme (**El Wn de los Tutores**) y un header sticky consistente en todas las vistas para navegar y cotizar con confianza.
- HU-2. Como buscador web, quiero encontrar una sola etiqueta `<link rel="canonical">` y bloques JSON-LD seguros por ruta para indexar correctamente el sitio bajo `https://elwndelostutores.cl`.
- HU-3. Como desarrollador C#, quiero contar con un único adaptador JSInterop para el carrito, validaciones de dominio sin duplicación y un `netlify.toml` reproducible en Linux con `.NET 10`.

## Requisitos funcionales (EARS)
- **RF-1 (`RN-04`, `RN-05`, `RN-06` - Unificación de marca oficial):** EL SISTEMA utilizará de forma uniforme la marca **"El Wn de los Tutores"**, el handle **`@elwndelostutores`** y la URL base **`https://elwndelostutores.cl`** en `SiteConfig`, constructores WhatsApp/SEO, `appsettings.json`, `index.html`, `robots.txt`, `sitemap.xml`, `AnatomyComparisonSection.razor` y `README.md`.
- **RF-2 (`RN-05`, `RN-06` - SEO sin etiquetas duplicadas y escape JSON-LD):**
  - EL SISTEMA mantendrá en `wwwroot/index.html` únicamente los metadatos globales invariantes (`charset`, `viewport`, iconos, `og:type`, `og:site_name`, `og:locale`, `og:image*`, `twitter:card`, `twitter:image`) y delegará `description`, `canonical`, `og:title`, `og:description`, `og:url`, `twitter:title` y `twitter:description` exclusivamente a `<HeadContent>` de cada página, sin usar *em dashes*.
  - CUANDO `SeoStructuredDataBuilder` serialice cualquier documento JSON-LD, EL SISTEMA escapará toda secuencia `</` como `<\/` para impedir cierres prematuros de `<script type="application/ld+json">`.
- **RF-3 (`RN-03`, `RN-04`, `RN-05` - Desduplicación JSInterop, validación telefónica y paridad UX):**
  - EL SISTEMA centralizará las invocaciones a `./js/cartInterop.js` en un único servicio `CartJsInterop` (`Scoped`, `IAsyncDisposable`) consumido por `LocalStorageCartAdapter`, `WhatsAppCheckoutGateway`, `Productos.razor` y `CartPanel.razor`.
  - EL SISTEMA compartirá la validación de formato y rango de dígitos telefónicos en `Tutores.Domain.Checkout` entre `CheckoutForm` y `ContactForm`.
  - CUANDO el formulario de `CartPanel.razor` falle la validación, EL SISTEMA expondrá `aria-required="true"` en sus campos obligatorios y moverá el foco al primer control inválido.
  - SI el producto recomendado en `TutorRecommenderSection.razor` ya alcanzó `Cart.MaxQuantityPerItem` (`99`), ENTONCES EL SISTEMA informará al usuario que alcanzó el máximo permitido en lugar de confirmar una adición inexistente.
- **RF-4 (`RN-06` - Header sticky global y navegación entre rutas):**
  - MIENTRAS el usuario haga scroll en cualquier ruta del sitio, EL SISTEMA actualizará el estado `.is-scrolled` de `.site-header` desde `MainLayout.razor` y restablecerá el scroll vertical al inicio al cambiar de ruta base (salvo navegación con ancla `#` o parámetro `?destacado=`).
  - MIENTRAS el usuario permanezca en `Home.razor`, EL SISTEMA inicializará el `IntersectionObserver` de `[data-reveal]` sin recrearlo innecesariamente en renders secundarios y limpiará variables CSS de scroll al desmontar la portada.
- **RF-5 (Preparación de deploy en Netlify e higiene del repositorio):** EL SISTEMA proveerá instalación automática de `.NET 10 SDK`, limpieza previa de `dist/` y cabeceras HTTP de seguridad en `netlify.toml`, corregirá mojibake UTF-8 y selectores huérfanos en `wwwroot/css/app.css`, eliminará `specs/001-ejemplo-base/` y actualizará `README.md`.

## Requisitos no funcionales
- **RNF-1 (Trazabilidad SDD):** Todo cambio llevará marcas `INI SPEC-009` y `FIN SPEC-009` sin borrar ni sobrescribir marcas `SPEC-001` a `SPEC-008`.
- **RNF-2 (Ponytail y Anti-Slop):** Cero dependencias NuGet/JS nuevas, cero *em dashes* en copy o metadatos, contraste WCAG AA intacto.
- **RNF-3 (Determinismo en pruebas):** `dotnet build`, `dotnet test` y `dotnet publish` en verde con `0` advertencias.

## Casos límite y Criterios de Aceptación (Given / When / Then)
- **CA-01 (Unificación de marca):** *Dado* un `SiteConfig` por defecto o cargado desde `appsettings.json`, *cuando* se generan enlaces de Instagram, mensajes de WhatsApp, JSON-LD o se renderiza la tabla comparativa del Home, *entonces* todos reflejan `"El Wn de los Tutores"`, `"@elwndelostutores"` y `"https://elwndelostutores.cl"`.
- **CA-02 (SEO sin canonical duplicado y JSON-LD seguro):** *Dado* el sitio cargado en `/productos` o `/contacto`, *cuando* se inspecciona `<head>`, *entonces* existe exactamente un `<link rel="canonical">` correspondiente a la ruta activa, y si un texto de catálogo contiene `</script>`, `SeoStructuredDataBuilder` emite `<\/script>`.
- **CA-03 (Tope 99 en recomendador y foco en checkout):** *Dado* un carrito con `99` unidades del producto recomendado, *cuando* el usuario pulsa `"Agregar a cotización"` en el Home, *entonces* recibe el aviso de tope máximo; y *dado* un envío incompleto en `CartPanel`, *cuando* falla la validación, *entonces* el foco pasa al primer campo inválido con `aria-required="true"`.
- **CA-04 (Header sticky entre rutas):** *Dado* el usuario haciendo scroll en `/` y luego navegando a `/contacto`, *cuando* aterriza en `/contacto`, *entonces* la vista inicia en el tope con `.site-header` sin `.is-scrolled` y activa `.is-scrolled` al volver a hacer scroll en `/contacto`.

## Fuera de alcance
- Backend `Tutores.Api`, base de datos o pasarela de pagos (diferidos a V2).

## Criterios de finalización (Definition of Done)
- Tareas `T1` a `T5` implementadas una a una por el subagente `implementer` (`Model: "flash"`).
- Validación final con `dotnet build`, `dotnet test`, `dotnet publish` y `reviewer`.
- `MEMORY.md` actualizado e informe técnico generado en `docs/informe-SPEC-009.md` y `docs/informe-SPEC-009.html`.
