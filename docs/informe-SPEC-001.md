# Informe Técnico — SPEC-001: Fundación, Dominio y Catálogo Base

> **Propósito:** Documento didáctico de cierre para desarrolladores junior o semi senior que explica **qué** se construyó, **cómo** se conectan las capas en .NET 10, **por qué** se tomaron estas decisiones y **cómo** probar esta entrega.

* **Spec de referencia:** `specs/001-fundacion-y-dominio/spec.md`
* **Estado:** Implementada y validada
* **Reglas SSOT cubiertas:** `RN-01`, `RN-02`, `RN-03`, `RN-04`, `TR-01`, `TR-02`, `CA-01`, `CA-02`, `CA-03`, `CL-01`, `CL-02`, `CL-03`

---

## 1. Resumen Ejecutivo (Qué Problema Resuelve)
En lugar de mezclar cálculos de dinero, validaciones y texto de WhatsApp dentro de componentes visuales Blazor, `SPEC-001` separa toda la lógica de negocio en una librería pura de C# (`Tutores.Domain`). Esto permite probar cada regla en milisegundos con `xUnit`, compilar el sitio web (`Tutores.Web`) como archivos estáticos gratuitos en Netlify y dejar el código listo para conectar una API ASP.NET Core con Dapper y SQL Server en la Versión 2.0 sin reescribir el dominio.

---

## 2. Mapa de Componentes y Archivos Creados

| Capa / Módulo | Archivo | Responsabilidad |
| :--- | :--- | :--- |
| **Solución y Despliegue** | `TutoresMusgo.sln`, `netlify.toml`, `.gitignore` | Orquesta los 3 proyectos `.NET 10`, configura el build de Netlify y evita subir `bin/`, `obj/` y `dist/` a Git. |
| **Dominio (Config)** | `src/Tutores.Domain/Configuration/SiteConfig.cs` | Centraliza marca (`Musgo Vivo`), WhatsApp (`56900000000`), Instagram y `SiteBaseUrl` (para migrar fácil a un dominio `.cl`). |
| **Dominio (Catálogo)** | `src/Tutores.Domain/Entities/Product.cs` | Define `Product`, `ProductCategory` (`tutor` / `pack`) y `CatalogValidator` (valida unicidad de `Id`/`Slug`, precios `> 0` y `Alt` obligatorio). |
| **Dominio (Dinero)** | `src/Tutores.Domain/Formatting/ClpFormatter.cs` | Formatea enteros en pesos chilenos (`$8.990`, `$1.234.567`) sin depender del idioma del navegador del usuario. |
| **Dominio (Carrito)** | `src/Tutores.Domain/Entities/Cart.cs` | Gestiona `CartItem` y `Cart`: acumula unidades (tope `99`), elimina al bajar de `1`, vacía, limpia datos corruptos y calcula el total CLP con `checked`. |
| **Dominio (WhatsApp)** | `src/Tutores.Domain/Checkout/CheckoutForm.cs`, `WhatsAppQuoteBuilder.cs` | Valida `Nombre`, `Comuna` y `Teléfono` (`>= 8` dígitos), construye el detalle con subtotales y genera el enlace seguro `https://wa.me/...`. |
| **Presentación (Web)** | `src/Tutores.Web/wwwroot/data/products.json`, `index.html`, `css/app.css`, `Layout/MainLayout.razor`, `Pages/*.razor` | Catálogo inicial (`50`, `70`, `100` cm y packs), tokens de `DESIGN.md`, barra de navegación separada (`Inicio`, `Productos`, `Contacto`, `Cotizar (0)`) y rutas base sin 404. |
| **Pruebas (xUnit)** | `tests/Tutores.Domain.Tests/*.cs` | 48 pruebas unitarias deterministas cubriendo catálogo, CLP, carrito y checkout WhatsApp. |

---

## 3. Decisiones Técnicas Clave (El "Por Qué")

* **Separar `Tutores.Domain` de `Tutores.Web`:** Si hubiéramos puesto los cálculos dentro de los `.razor`, no podríamos probarlos rápido sin levantar un navegador ni reutilizarlos en V2 cuando exista `Tutores.Api` (ASP.NET Core + Dapper).
* **Formateo CLP independiente de `CultureInfo.CurrentCulture`:** En Blazor WebAssembly, la cultura del navegador depende del dispositivo del visitante. Si alguien entra desde un celular configurado en inglés (`en-US`), `ToString("C")` mostraría comas o decimales incorrectos. `ClpFormatter` usa un `NumberFormatInfo` fijo con `.` como separador de miles y `0` decimales.
* **Aritmética `checked` y tope de `99` unidades por ítem:** Evita desbordamientos silenciosos de enteros al multiplicar `precio * cantidad`.
* **Blazor WASM sin Bootstrap:** Se generó con `--empty` para aplicar el diseño botánico editorial de `DESIGN.md` con CSS nativo limpio y sin cargar kilobytes innecesarios.
* **`SiteBaseUrl` único:** Todas las rutas internas son relativas (`/productos`, `/contacto`). Cuando conectes tu dominio `.cl` en NIC Chile y Netlify, solo actualizas `SiteBaseUrl` para las etiquetas SEO/OpenGraph.

---

## 4. Seguridad, Privacidad y Casos Borde Cubiertos

* **Protección de datos (Ley 21.719):** En V1 no se persisten ni registran en consola (`Console.WriteLine` / `ILogger`) el `Nombre`, `Comuna` ni `Teléfono` del comprador.
* **Prevención de ruptura/inyección en URLs de WhatsApp:** `WhatsAppQuoteBuilder` usa `Uri.EscapeDataString` sobre todo el mensaje para que caracteres como `&`, `?`, `#`, `+`, `ñ` o tildes (ej. `Ñuñoa`) viajen intactos sin cortar la query de `https://wa.me/`.
* **Resiliencia ante datos corruptos:** `Cart.Sanitize` descarta ítems nulos, productos que ya no existen en el catálogo o cantidades menores a `1`, consolidando duplicados.

---

## 5. Cómo Verificar y Probar Esta Entrega

1. **Compilar toda la solución:** `dotnet build`
2. **Ejecutar las 48 pruebas unitarias:** `dotnet test`
3. **Generar el sitio estático para Netlify:** `dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist`
4. **Probar localmente en el navegador:** `dotnet run --project src/Tutores.Web/Tutores.Web.csproj` y navegar entre `/`, `/productos` y `/contacto`.
