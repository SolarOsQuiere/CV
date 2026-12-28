# Fuentes e iconos de terceros (alojados en local)

No se pide ninguna fuente ni icono a un CDN. Todo se sirve desde aquí, enlazado a través de `css/design-system.css`.

| Qué | Versión | Origen | Licencia | Dónde |
|---|---|---|---|---|
| Font Awesome Free | 5.15.4 | paquete npm `@fortawesome/fontawesome-free` | Iconos CC BY 4.0, fuentes SIL OFL 1.1, código MIT | `vendor/fontawesome` |
| Devicon | 2.16.0 | paquete npm `devicon` | MIT | `vendor/devicon` |
| Saira Extra Condensed (500, 700) y Muli (400, 400i, 800, 800i) | Google Fonts v15 / v34 | Google Fonts | SIL OFL 1.1 | `fonts/` + `css/fonts.css` |

## Cambios respecto al original

- **Font Awesome y Devicon**: en los `@font-face` se han quitado los formatos obsoletos (`eot`, `svg`, y `ttf` en Font Awesome) y se conservan `woff2`/`woff` (y `ttf` en Devicon). Nada más.
- **Google Fonts**: solo los subconjuntos `latin` y `latin-ext`, suficientes para español e inglés. `css/fonts.css` se generó a partir del CSS que sirve Google; no se edita a mano.
- Ya no se carga el JavaScript de Font Awesome 6 (`all.js`, ~1,5 MB): los iconos se pintan con la fuente de Font Awesome 5, igual que ya hacía el documento imprimible.

## Actualizar una versión

Descargar el paquete npm de la nueva versión, sustituir la carpeta correspondiente, repetir la limpieza de `@font-face` descrita arriba y comprobar en el Storybook (átomo `Icon`, molécula `TechTile`) que los iconos se ven.
