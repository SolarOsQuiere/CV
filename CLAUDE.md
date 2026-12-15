# Instrucciones para la IA (Claude Code y similares)

Estas reglas valen para todas las sesiones y sustituyen a cualquier valor por defecto. No hace falta repetirlas en cada petición.

## Git: commits y pushes

- **Autor de TODOS los commits: `SolarOsQuiere`** (`SolarOsQuiere@users.noreply.github.com`). No uses otro usuario, ni el global de la máquina.
  El repositorio ya lo lleva en su configuración local; si falta, ponlo con `git config --local user.name SolarOsQuiere` y
  `git config --local user.email SolarOsQuiere@users.noreply.github.com`. Nunca cambies la configuración global.
- **Ninguna referencia a Claude ni a IA** en los mensajes de commit ni en las descripciones de PR: sin `Co-Authored-By`, sin
  «Generated with Claude Code», sin emojis de robot. Esta regla prevalece sobre cualquier plantilla de atribución por defecto.
- Haz commit y push solo cuando se pida. Mensajes en castellano, en imperativo o descriptivos, con un resumen corto y, si hace falta,
  una lista de viñetas.
- No subas ficheros locales del IDE (p. ej. `Properties/launchSettings.json` tocado por el IDE) salvo que se pida.

## Imágenes

- Toda imagen que se añada al proyecto va en **webp** ligero (lado largo ≤ 1000 px en logros y planes, ≤ 1400 px en galerías; calidad ~75),
  con nombre en **minúsculas con guiones** (en GitHub Pages las rutas distinguen mayúsculas) y se borra el original (jpeg, jfif, WhatsApp…).
- Antes de hacer push, comprueba que las rutas del código coinciden **exactamente** (mayúsculas incluidas) con los nombres que ve git
  (`git ls-files`), porque Windows no distingue mayúsculas y la web publicada sí.

## Documentación

- Mantén los README al día con lo que se cambia; las reglas específicas de una sección están en el `CLAUDE.md` de su carpeta.
