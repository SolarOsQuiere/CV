# Solar.Storybook

Banco de pruebas visual de los componentes de la web, organizado según **Atomic Design**.
Es solo una herramienta de desarrollo: **no se publica ni se despliega** (el workflow de GitHub Actions publica únicamente `src/Solar.Web`).
Es **Blazor Server** (interactivo en el servidor): carga al instante, sin descargar .NET al navegador. La web (`Solar.Web`) sigue siendo WebAssembly.

## Cómo arrancarlo

```powershell
dotnet run --project src/Solar.Storybook --urls http://localhost:6006
```

Con recarga automática al editar componentes o stories:

```powershell
dotnet watch --project src/Solar.Storybook --urls http://localhost:6006
```

(En Visual Studio: poner `Solar.Storybook` como proyecto de inicio.)

## Cómo está organizado el código

La arquitectura (Design System oficial + una sección por zona funcional) y sus reglas están en [`../README.md`](../README.md).
El menú del Storybook sigue esa misma estructura: **Contexto → Nivel de Atomic Design → componente**.

```
Solar.Storybook/Stories/
├── DesignSystem/{Atoms,Molecules,Organisms,Templates}/   ← todos los componentes de SD (la carpeta no se llama SD para no sombrear el espacio de nombres SD)
└── Marina/{Atoms,Organisms}/                             ← componentes de Marina (proyecto Modules/Marina)
```

La sección de una story se deduce del ensamblado del componente indicado en `Component`; las carpetas de `Stories/` son solo orden.

## Cómo añadir una story

1. Crea el componente en el nivel que corresponda de su proyecto (`SD` o un contexto como `Marina`).
2. Crea `Stories/<Contexto>/<Nivel>/<Componente>Story.razor`:

```razor
@attribute [Story(StoryLevel.Atoms, "Chip", Component = typeof(Chip),
    Description = "Etiqueta pequeña. Para agrupar varias usa ChipList.")]

<StoryVariant Title="Por defecto" Code="@("<Chip Text=\"Blazor\" />")">
    <Chip Text="Blazor" />
</StoryVariant>
```

No hay que registrarla en ningún sitio: se descubre sola por reflexión y aparece en el menú, dentro de su contexto y nivel. La tabla de parámetros se genera leyendo los `[Parameter]` del componente indicado en `Component`.

- `StoryVariant` pinta una variante con su título, descripción y, opcionalmente, un fragmento de código.
- Para lo que usa `position: fixed` (cabeceras) añade `Frame="true" Height="320px"`: el marco hace de "pantalla".
- Los datos de ejemplo comunes (imágenes, menú, tecnologías…) están en `Infrastructure/Sample.cs`.

## Barra de herramientas

- **Móvil / Tablet / Escritorio**: cambia el ancho del lienzo (es un `<iframe>`, así que las media queries responden como en la web real).
- **Claro / Gris / Oscuro**: fondo del lienzo, para ver cómo se comporta la transparencia o el contraste.
- El botón de la derecha abre el lienzo solo, en una pestaña nueva.

## Assets (CSS, fuentes, iconos e imágenes)

El CSS, las fuentes y los iconos viven en `SD/wwwroot` (`_content/SD/`); las imágenes, en el `wwwroot` de su sección (`_content/SD/assets/`, `_content/Marina/`). La web y el Storybook los sirven igual. No hay copias:

```
SD/wwwroot/
├── css/design-system.css          ← único punto de entrada: cada frontal enlaza solo este fichero
├── css/fonts.css       ← @font-face de Saira Extra Condensed y Muli (Google Fonts, alojadas en local)
├── fonts/              ← woff2 de esas fuentes (subconjuntos latin y latin-ext)
├── vendor/fontawesome/ ← Font Awesome Free 5.15.4 (css + webfonts + licencia)
├── vendor/devicon/     ← Devicon 2.16.0 (css + fuentes + licencia)
```

- Las rutas de las imágenes están en `SD/Assets/AssetPaths.cs`; las stories las usan desde `Infrastructure/Sample.cs`.
- Para añadir una hoja de estilos global, se importa en `design-system.css` y no hay que tocar ningún `index.html`.
- Se queda en la web (`CV/wwwroot`) lo que es de una página concreta o del arranque: el favicon, `splash.css`, `scripts.js` y el service worker.
- Las fuentes e iconos ya no se piden a ningún CDN: la web funciona sin depender de terceros.
