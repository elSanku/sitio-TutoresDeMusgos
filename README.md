# Musgo Vivo — Tutores de Musgo *Sphagnum*

Sitio web comercial, catálogo interactivo y cotizador directo por WhatsApp para emprendimiento de tutores verticales autoportantes de musgo *Sphagnum* natural (sin varilla metálica ni óxido) en Santiago, Chile.

---

## Stack Tecnológico

* **Lenguaje / Runtime:** C# / .NET 10 LTS
* **Frontend (V1):** Blazor WebAssembly Standalone (compilado a archivos estáticos, sin Bootstrap ni librerías UI genéricas)
* **Diseño y UI:** CSS nativo gobernado por [`DESIGN.md`](DESIGN.md) y [`docs/design-reference.jpg`](docs/design-reference.jpg) (Mobile-First, WCAG AA)
* **Pruebas:** xUnit (`103` pruebas unitarias deterministas sobre la capa de dominio)
* **Despliegue y Formularios:** Netlify + Netlify Forms (`netlify.toml`)
* **Escalamiento V2 (planificado):** ASP.NET Core Minimal API + Dapper + SQL Server / Azure SQL + pasarela de pagos Chile

---

## Estructura del Proyecto

```text
sitio-TutoresDeMusgos/
├── src/
│   ├── Tutores.Domain/          # Entidades, catálogo, formateo CLP, carrito y constructor WhatsApp (C# puro)
│   └── Tutores.Web/             # Blazor WebAssembly Standalone (vistas /, /productos, /contacto, CSS y products.json)
├── tests/
│   └── Tutores.Domain.Tests/    # Suite xUnit trazada a RN-xx / TR-xx / CA-xx
├── specs/
│   └── 001-fundacion-y-dominio/ # Especificación, plan y tareas de SPEC-001
├── docs/
│   ├── constitution.md          # Principios técnicos innegociables
│   ├── especificacion_tecnica_ia.md # Fuente Única de Verdad (SSOT)
│   ├── design-reference.jpg     # Referencia visual aprobada
│   └── informe-SPEC-001.html    # Informe técnico didáctico de SPEC-001
├── DESIGN.md                    # Sistema de diseño editorial botánico
├── AGENTS.md                    # Convenciones y comandos para agentes SDD
├── netlify.toml                 # Configuración de build estático y rutas SPA
└── TutoresMusgo.sln             # Solución .NET 10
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

## Estado SDD (Fases V1)

* **`SPEC-001` — Fundación .NET 10, Dominio y Catálogo Base:** Implementada y validada (`48/48` pruebas en verde). Ver [`docs/informe-SPEC-001.html`](docs/informe-SPEC-001.html).
* **`SPEC-002` — Vista Principal (`/` - Home):** Implementada y validada. Ver [`docs/informe-SPEC-002.html`](docs/informe-SPEC-002.html).
* **`SPEC-003` — Catálogo (`/productos`) + Carrito `localStorage` y Checkout WhatsApp:** Implementada y validada. Ver [`docs/informe-SPEC-003.html`](docs/informe-SPEC-003.html).
* **`SPEC-004` — Contacto (`/contacto`), Netlify Forms y Página 404:** Implementada y validada (`103/103` pruebas totales en verde). Ver [`docs/informe-SPEC-004.html`](docs/informe-SPEC-004.html).
