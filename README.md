# El Wn de los Tutores - Tutores de Musgo *Sphagnum*

Sitio web comercial, catálogo interactivo y cotizador directo por WhatsApp para emprendimiento de tutores verticales autoportantes de musgo *Sphagnum* natural (sin varilla metálica ni óxido) en Santiago, Chile.

---

## Stack Tecnológico

* **Lenguaje / Runtime:** C# / .NET 10 LTS
* **Frontend (V1):** Blazor WebAssembly Standalone (compilado a archivos estáticos, sin Bootstrap ni librerías UI genéricas)
* **Diseño y UI:** CSS nativo gobernado por [`DESIGN.md`](DESIGN.md) y [`docs/design-reference.jpg`](docs/design-reference.jpg) (Mobile-First, WCAG AA)
* **Pruebas:** xUnit (`123` pruebas unitarias deterministas sobre la capa de dominio)
* **Despliegue y Formularios:** Netlify + Netlify Forms (`netlify.toml`)
* **Escalamiento V2 (planificado):** ASP.NET Core Minimal API + Dapper + SQL Server / Azure SQL + pasarela de pagos Chile

---

## Estructura del Proyecto

```text
sitioWeb-SoportesDeMusgo/
├── src/
│   ├── Tutores.Domain/                   # Entidades, catálogo, formateo CLP, carrito y constructor WhatsApp (C# puro)
│   └── Tutores.Web/                      # Blazor WebAssembly Standalone (vistas /, /productos, /contacto, CSS y products.json)
├── tests/
│   └── Tutores.Domain.Tests/             # Suite xUnit trazada a RN-xx / TR-xx / CA-xx (123 pruebas)
├── specs/
│   ├── 001-fundacion-y-dominio/          # Especificación, plan y tareas de SPEC-001
│   ├── 002-vista-home/                   # Especificación, plan y tareas de SPEC-002
│   ├── 003-catalogo-carrito-whatsapp/    # Especificación, plan y tareas de SPEC-003
│   ├── 004-contacto-netlify-forms/       # Especificación, plan y tareas de SPEC-004
│   ├── 005-pulido-ux-y-animaciones/      # Especificación, plan y tareas de SPEC-005
│   ├── 006-correcciones-y-pulido/        # Especificación, plan y tareas de SPEC-006
│   ├── 007-seo-metadatos-y-jsonld/       # Especificación, plan y tareas de SPEC-007
│   ├── 008-secciones-dinamicas-home/     # Especificación, plan y tareas de SPEC-008
│   └── 009-coherencia-y-optimizacion/    # Especificación, plan y tareas de SPEC-009
├── docs/
│   ├── constitution.md                   # Principios técnicos innegociables
│   ├── especificacion_tecnica_ia.md      # Fuente Única de Verdad (SSOT)
│   ├── design-reference.jpg              # Referencia visual aprobada
│   └── informe-SPEC-001..009.{md,html}   # Informes técnicos didácticos por fase SDD
├── DESIGN.md                             # Sistema de diseño editorial botánico
├── AGENTS.md                             # Convenciones y comandos para agentes SDD
├── netlify.toml                          # Configuración de build .NET 10, cabeceras y rutas SPA
└── TutoresMusgo.sln                      # Solución .NET 10
```

---

## Comandos Principales

```powershell
# Compilar toda la solución
dotnet build

# Ejecutar pruebas unitarias de dominio (xUnit)
dotnet test

# Ejecutar aplicación localmente
dotnet run --project src/Tutores.Web/Tutores.Web.csproj

# Publicar archivos estáticos para Netlify en dist/wwwroot
dotnet publish src/Tutores.Web/Tutores.Web.csproj -c Release -o dist
```

---

## Estado SDD

* **`SPEC-001` - Fundación .NET 10, Dominio y Catálogo Base:** Implementada y validada (`48/48` pruebas en verde). Ver [`docs/informe-SPEC-001.html`](docs/informe-SPEC-001.html).
* **`SPEC-002` - Vista Principal (`/` - Home):** Implementada y validada. Ver [`docs/informe-SPEC-002.html`](docs/informe-SPEC-002.html).
* **`SPEC-003` - Catálogo (`/productos`) + Carrito `localStorage` y Checkout WhatsApp:** Implementada y validada. Ver [`docs/informe-SPEC-003.html`](docs/informe-SPEC-003.html).
* **`SPEC-004` - Contacto (`/contacto`), Netlify Forms y Página 404:** Implementada y validada (`103/103` pruebas totales en verde). Ver [`docs/informe-SPEC-004.html`](docs/informe-SPEC-004.html).
* **`SPEC-005` - Pulido UX, Animaciones de Scroll e Interactividad:** Implementada y validada. Ver [`docs/informe-SPEC-005.html`](docs/informe-SPEC-005.html).
* **`SPEC-006` - Correcciones Técnicas, Consolidación y Pulido Visual:** Implementada y validada. Ver [`docs/informe-SPEC-006.html`](docs/informe-SPEC-006.html).
* **`SPEC-007` - SEO Técnico, Metadatos por Ruta y Datos Estructurados:** Implementada y validada. Ver [`docs/informe-SPEC-007.html`](docs/informe-SPEC-007.html).
* **`SPEC-008` - Nuevas Secciones Dinámicas en Home y Conversión Rápida:** Implementada y validada. Ver [`docs/informe-SPEC-008.html`](docs/informe-SPEC-008.html).
* **`SPEC-009` - Coherencia de Marca, Optimización Técnica y Preparación de Deploy:** Implementada (`T1`-`T5`, `123` pruebas xUnit). Ver [`docs/informe-SPEC-009.html`](docs/informe-SPEC-009.html).
