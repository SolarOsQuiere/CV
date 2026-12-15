# Reglas de esta sección (para la IA)

- **Imagen suelta sin logro**: si hay en `wwwroot/logros/` una imagen que no usa ningún logro de `MarinaLogros.cs`, crea un logro nuevo
  en la categoría **Común** (`Conseguido: true`, con esa `Imagen`) y con la insignia `Nuevo: true`. Lo mismo con `wwwroot/planes/`:
  un plan **hecho** con su foto. Una imagen en `wwwroot/portada/` se añade a `MarinaFotos.cs`.
- Los logros **añadidos hoy** salen con `Nuevo: true`; los bloqueados llevan solo `Pista` (sin `Conseguido` ni `Desbloqueo`).
- **No pongas referencias a esta sección en la documentación general** (`README.md` de `src/` y del Storybook): es una sección oculta.
  Solo se documenta en `LEEME.md` de esta carpeta.
- No reintroducir cuenta atrás, red flags ni scrabble: se retiraron a propósito.
