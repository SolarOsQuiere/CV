# Arquitectura

La web personal es **Solar.Web** (Blazor WebAssembly). Se compone de **secciones**: cada una es un contexto funcionalmente
independiente (estilo bounded context) en su propio proyecto, y todas se construyen sobre el **Design System** común, que se instala como
paquete NuGet. El host solo ensambla.

```
src/
├── Solar.Web/            Host: arranque, Router, index.html, splash y service worker. Solo ensambla las secciones. Es lo único que se despliega
└── Modules/              Todas las secciones (contextos), una carpeta por proyecto
    ├── CV/               Sección CV: páginas, menú, textos (.resx), documento imprimible y carrusel
    ├── PasswordManager/  Sección PasswordManager: calculador de claves y PINs deterministas (en /PasswordManager)
    └── BlazorDocs/       Sección SolarBlazorDocs: demo de la librería Razor → PDF (factura y certificado, en /BlazorDocs)
```

Los proyectos de sección se llaman solo por su nombre (`CV`, `PasswordManager`, …); lo común lleva el prefijo `Solar.`.

## Reglas (la primera se comprueba al compilar)

1. **Dependencias**: una sección solo depende del Design System; nunca de otra sección.
   Lo vigila `Directory.Build.targets` (`ContextProjects`): si se rompe, falla la compilación.
2. **Estilo común**: el CSS global, las tipografías y los tokens `--cv-*` vienen en el paquete (`_content/SD/css/design-system.css`). Las secciones
   usan los tokens y su CSS propio va en `.razor.css` (aislado). Ninguna sección define colores o fuentes sueltos.
3. **Componentes visuales**: todo componente reutilizable (aunque hoy solo lo use una sección) va en el Design System; las secciones solo
   contienen páginas, datos, textos y lógica propia.
4. **Assets**: los de una sección, en su `wwwroot` (`_content/CV/…`, `_content/PasswordManager/…`). Las rutas de las imágenes del CV están en
   `Modules/CV/Shared/Constants/AssetPaths.cs`.
5. **Los componentes del Design System se usan con el prefijo `SD.`**: `<SD.Chip />`, `<SD.CvButton />`… Los tipos (`NavEntry`, `ButtonVariant`…)
   se usan con `@using SD`.

## Design System

Vive en su propio repositorio, [Solar.DesignSystem](https://github.com/SolarOsQuiere/Solar.DesignSystem), con su Storybook, y se publica en
nuget.org como `Solar.DesignSystem`. Para usar una versión nueva, cambia el número en los `.csproj` que lo referencian: el de `Solar.Web` y
los de `Modules/`. Todos llevan la misma.

## Enlaces entre secciones públicas

Las secciones **públicas** (hoy CV, PasswordManager y SolarBlazorDocs) se enlazan entre sí con `SD.SectionSwitcher`, en la cabecera de cada una. La lista se registra
una sola vez en el host (`Solar.Web/Program.cs`, `AddSiteSections(...)`) y cada sección la lee de `SiteSectionCatalog`, así que las secciones no
dependen unas de otras. Al añadir una sección pública, regístrala
ahí y pon el `SD.SectionSwitcher` en su cabecera.

## Cómo añadir una sección nueva (p. ej. `Foo`)

1. Crea una Razor Class Library `src/Modules/Foo` (copia `Modules/PasswordManager/PasswordManager.csproj`): referencia solo al paquete `Solar.DesignSystem`. Declara su layout con `@layout`.
2. Añade `Foo` a `ContextProjects` en `src/Directory.Build.targets` y al `CV.slnx`.
3. Referéncialo en `src/Solar.Web/Solar.Web.csproj` y añade su ensamblado a `_secciones` en `src/Solar.Web/App.razor`. Si necesita servicios,
   crea un `AddFoo()` (como `AddCvSection()`) y llámalo en `Program.cs`.

## Paquetes locales (SolarBlazorDocs 11.0.0)

El módulo BlazorDocs y el CV usan `SolarBlazorDocs.Browser` / `.Abstractions` 11.0.0, que aún no está publicado en nuget.org. Los `.nupkg` están en
`local-packages/` y el `nuget.config` de la raíz los añade como origen. Cuando se publique la 11.0.0, se pueden borrar esa carpeta y el origen `local`.
La demo corre solo en el navegador (motor `Browser`); los motores PDF (Chromium) y Excel son de servidor y no forman parte de la web.

Ver también `Modules/PasswordManager/LEEME.md` y `Modules/BlazorDocs/LEEME.md`.
