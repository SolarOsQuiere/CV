# Arquitectura

Un único frontal, **Solar.Web** (Blazor WebAssembly), que es la web personal. Se compone de **secciones**: cada una es un contexto
funcionalmente independiente (estilo bounded context) en su propio proyecto, y todas se construyen sobre un **Design System oficial**
común. El host solo ensambla. El segundo frontal, **Solar.Storybook**, es el banco de pruebas visual (no se despliega).

```
src/
├── Solar.Web/            Host: arranque, Router, index.html, splash y service worker. Solo ensambla las secciones. Es lo único que se despliega
├── SD/                   Design System OFICIAL de toda la web: tokens, fuentes, iconos, CSS global y TODOS los componentes
│                         compartidos (genéricos y los del currículum: hero, timeline, tarjetas de curso/proyecto, tecnologías…)
├── Modules/              Todas las secciones (contextos), una carpeta por proyecto
│   ├── CV/               Sección CV: páginas, menú, textos (.resx), documento imprimible y carrusel
│   ├── Marina/           Sección Marina: página oculta (planes, logros, red flags, scrabble)
│   ├── PasswordManager/  Sección PasswordManager: calculador de claves y PINs deterministas (en /PasswordManager)
│   └── BlazorDocs/       Sección SolarBlazorDocs: demo de la librería Razor → PDF (factura y certificado, en /BlazorDocs)
└── Solar.Storybook/      Banco de pruebas visual del Design System y de las secciones
```

Los proyectos de sección se llaman solo por su nombre (`CV`, `Marina`, …); lo común lleva el prefijo `Solar.`.

## Reglas (la primera se comprueba al compilar)

1. **Dependencias**: una sección solo depende de `SD`; nunca de otra sección. El Design System no depende de ninguna sección.
   Lo vigila `Directory.Build.targets` (`ContextProjects`): si se rompe, falla la compilación.
2. **Estilo común**: todo el CSS global y las tipografías viven en `SD/wwwroot/css` (entrada única `design-system.css`, con los
   tokens `--cv-*`). Las secciones usan los tokens y su CSS propio va en `.razor.css` (aislado). Ninguna sección define colores o fuentes sueltos.
3. **Componentes visuales**: todo componente reutilizable (aunque hoy solo lo use una sección) es del Design System oficial; las secciones solo
   contienen páginas, datos, textos y lógica propia. Son presentacionales: sin servicios, sin localización, sin rutas; todo por parámetros y
   `EventCallback`.
4. **Assets**: los del Design System, en su `wwwroot` (`_content/SD/…`, rutas en `Assets/AssetPaths.cs`); los de una sección, en
   el suyo (`_content/Marina/…`, `_content/CV/…`).
5. **Atomic Design** en el Design System: `Atoms/ Molecules/ Organisms/ Templates/`; un nivel solo usa niveles iguales o inferiores.
6. **Los componentes del Design System se usan con el prefijo `SD.`**: `<SD.Chip />`, `<SD.CvButton />`… Todos viven en el espacio de nombres `SD`
   (las carpetas son solo orden): cada `.razor` de `SD/` lleva `@namespace SD` en su primera línea. Los tipos (`NavEntry`, `ButtonVariant`…) se
   usan con `@using SD`. El Storybook los muestra como `SD.Chip`.

## Enlaces entre secciones públicas

Las secciones **públicas** (hoy CV, PasswordManager y SolarBlazorDocs) se enlazan entre sí con `SD.SectionSwitcher`, en la cabecera de cada una. La lista se registra
una sola vez en el host (`Solar.Web/Program.cs`, `AddSiteSections(...)`) y cada sección la lee de `SiteSectionCatalog`, así que las secciones no
dependen unas de otras. Las **ocultas** (Marina) no se registran y por tanto no aparecen ni se enlazan. Al añadir una sección pública, regístrala
ahí y pon el `SD.SectionSwitcher` en su cabecera.

## Cómo añadir una sección nueva (p. ej. `Foo`)

1. Crea una Razor Class Library `src/Modules/Foo` (copia `Modules/Marina/Marina.csproj`): referencia solo a `SD` (`..\..\SD\SD.csproj`). Declara su layout con `@layout`.
2. Añade `Foo` a `ContextProjects` en `src/Directory.Build.targets` y al `CV.slnx`.
3. Referéncialo en `src/Solar.Web/Solar.Web.csproj` y añade su ensamblado a `_secciones` en `src/Solar.Web/App.razor`. Si necesita servicios,
   crea un `AddFoo()` (como `AddCvSection()`) y llámalo en `Program.cs`.
4. Storybook: referéncialo en `Solar.Storybook.csproj`, añade un `ContextInfo` en `Infrastructure/ContextInfo.cs` y su `@using global::Foo.…` en
   `_Imports.razor`. Las stories (`Stories/Foo/<Nivel>/XStory.razor`) se asignan a la sección solas, por el ensamblado de su `Component`.

## Paquetes locales (SolarBlazorDocs 11.0.0)

El módulo BlazorDocs y el CV usan `SolarBlazorDocs.Browser` / `.Abstractions` 11.0.0, que aún no está publicado en nuget.org. Los `.nupkg` están en
`local-packages/` y el `nuget.config` de la raíz los añade como origen. Cuando se publique la 11.0.0, se pueden borrar esa carpeta y el origen `local`.
La demo corre solo en el navegador (motor `Browser`); los motores PDF (Chromium) y Excel son de servidor y no forman parte de la web.

Ver también `Solar.Storybook/README.md`, `Modules/Marina/LEEME.md`, `Modules/PasswordManager/LEEME.md` y `Modules/BlazorDocs/LEEME.md`.
