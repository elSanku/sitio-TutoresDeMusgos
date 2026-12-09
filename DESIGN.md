# DESIGN.md — Sistema de Diseño: Musgo Vivo (Tutores de Musgo Sphagnum)

> **Dial: ENERGY 3 / RHYTHM 3 / MOTION 2**
> **Referencia visual aprobada:** [`docs/design-reference.jpg`](docs/design-reference.jpg)
> Dirección visual editorial botánica de alto impacto para V1. Todo componente Razor y hoja CSS en `src/Tutores.Web` debe usar estos tokens y reglas.

---

## 1. Identidad, Motivo Propio y Dirección Editorial
* **Concepto:** *Herbario técnico de autor*. Contraste dramático entre **selva profunda** (`#112217`) y **papel de herbario cálido** (`#F6F3EC`), con acento puntual en **terracota** (`#B85D3B`).
* **Motivo de identidad (Identity Motif):** Regla de escala vertical botánica (`50 cm` · `70 cm` · `100 cm`) y corte anatómico del tutor que muestra visualmente el **tramo inferior libre de musgo para anclaje** y la **malla rígida sin fierro interno**.
* **Por qué no es genérico (Regla R-31):**
  * **Color:** El bloque hero oscuro `#112217` hace resaltar el verde vivo de la *Monstera* y la textura húmeda del *Sphagnum*, mientras el resto del sitio respira en `#F6F3EC`.
  * **Ritmo (`RHYTHM 3`):** Ninguna sección repite la estructura de la anterior; se prohíben grillas simétricas de "3 tarjetas idénticas".
  * **Movimiento (`MOTION 2`):** Transiciones CSS suaves al hacer scroll y micro-interacciones en el selector de alturas (`50 / 70 / 100 cm`) y drawer del carrito.

---

## 2. Paleta de Color (2 base + 1 contraste + 1 acento)

| Token CSS | Hex | Uso exacto |
| :--- | :--- | :--- |
| `--bg-forest` | `#112217` | **Contraste hero / banda técnica:** Verde selva profundo |
| `--bg-canvas` | `#F6F3EC` | Fondo principal (papel de herbario cálido) |
| `--bg-surface` | `#EAE3D5` | Superficie secundaria para fichas y tabla comparativa |
| `--bg-card` | `#FCFBF7` | Tarjetas de producto y formulario |
| `--ink-primary` | `#182A1E` | Titulares y texto principal sobre fondo claro |
| `--ink-on-dark` | `#F4EFE6` | Texto principal sobre `--bg-forest` |
| `--ink-secondary` | `#4A584D` | Etiquetas de medidas, subtítulos |
| `--border-subtle` | `#D3CBB8` | Líneas finas `1px` estilo lámina botánica |
| `--accent-terracota` | `#B85D3B` | **Acento único:** CTA principal, badge de carrito y foco activo |
| `--accent-terracota-hover` | `#9E4B2D` | Hover / active del CTA principal |

---

## 3. Tipografía y Jerarquía

* **Display / Titulares (`--font-display`):** `'Fraunces', Georgia, serif` — Titulares grandes con fuerte contraste de escala (`clamp(2.5rem, 6vw, 4.75rem)` en Hero).
* **Interfaz / Especificaciones (`--font-sans`):** `'DM Sans', system-ui, -apple-system, sans-serif` con `font-variant-numeric: tabular-nums` en precios CLP (`$6.990`, `$8.990`, `$11.990`) y medidas (`50 cm`, `70 cm`, `100 cm`).

---

## 4. Arquitectura de Secciones (`RHYTHM 3` — Sin repetición)

1. **Navegación separada y limpia:** Marca editorial a la izquierda, enlaces (`Inicio`, `Productos`, `Contacto`) y botón terracota `Cotizar (N)` a la derecha. En móvil, áreas táctiles `>= 44px`.
2. **Home (`/`) — Composición asimétrica:**
   * **Hero dramático sobre `#112217`:** Titular serif oversized superpuesto sutilmente a fotografía editorial de gran formato de una *Monstera* trepando en el tutor, etiqueta técnica lateral (`SIN FIERRO · 100% SPHAGNUM · SANTIAGO`), y CTA único terracota (`Ver medidas y precios`).
   * **Bloque anatómico / comparativo (sin 3 cards iguales):** Lámina horizontal asimétrica comparando **Tutor común (fierro/madera que se oxida y pudre)** vs **Estructura Musgo Vivo (malla rígida + tramo de anclaje directo + apilable)**.
   * **Guía de uso en 2 tiempos:** Hidratación previa (evitar hidrofobia) + Anclaje en maceta, con tipografía numerada grande (`01` / `02`) estilo editorial.
   * **Selector visual de alturas (`50 · 70 · 100 cm`):** Escalera proporcional de alturas reales con acceso directo a `/productos`.
3. **Catálogo (`/productos`):** Grilla técnica con especificaciones (alto, diámetro, apertura de malla, precio CLP) + carrito persistente en `localStorage` con barra inferior en móvil / panel lateral en escritorio y cierre WhatsApp.
4. **Contacto (`/contacto`):** Formulario limpio con Netlify Forms (`netlify-honeypot`) + acceso directo a WhatsApp e Instagram.

---

## 5. Tokens CSS Base (`:root`)

```css
:root {
  --bg-forest: #112217;
  --bg-canvas: #F6F3EC;
  --bg-surface: #EAE3D5;
  --bg-card: #FCFBF7;
  --ink-primary: #182A1E;
  --ink-on-dark: #F4EFE6;
  --ink-secondary: #4A584D;
  --border-subtle: #D3CBB8;
  --accent-terracota: #B85D3B;
  --accent-terracota-hover: #9E4B2D;

  --font-display: 'Fraunces', Georgia, serif;
  --font-sans: 'DM Sans', system-ui, -apple-system, sans-serif;

  --radius-md: 8px;
  --radius-pill: 999px;
  --container-max: 1200px;
}
```
