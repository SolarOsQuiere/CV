# Sección PasswordManager

Calculador de claves y PINs deterministas: la misma **clave privada** + la misma **clave pública** (el sitio) + la misma longitud dan siempre
el mismo resultado. Todo se calcula en el navegador; no se guarda ni se envía nada. Procede de la app independiente `PasswordManager`
(Radzen), portada aquí con los componentes del Design System (`SD`).

- Rutas: `/PasswordManager` (`?tool=clave` o `?tool=codigo`) y `/PasswordManager/Documentacion`. No hay enlace desde el CV: se llega por URL.
- `Services/DeterministicSecretService.cs`: el algoritmo (SHA-512 con contador). **No lo cambies** o los resultados dejarán de coincidir con los ya usados.
- `Components/KeyGeneratorPanel.razor`: formulario (validación + cálculo) para clave y PIN; `Models/GeneratorKind.cs` guarda los límites y textos de cada uno.
- `PasswordManagerLayout.razor`: cabecera con `SD.SiteHeader`. `Pages/`: generador y documentación.
- Los campos, el selector y las tarjetas son del Design System: `SD.TextField`, `SD.NumberField`, `SD.FormField`, `SD.ResultField`,
  `SD.SegmentedControl`, `SD.InfoCard` (se ven en el Storybook del repositorio `Solar.DesignSystem`).
- Para quitar la sección: borrar esta carpeta y su `ProjectReference` (`Solar.Web.csproj`), su ensamblado en `_secciones` (`App.razor`),
  `AddPasswordManagerSection()` (`Program.cs`), la entrada de `CV.slnx` y de `ContextProjects` (`Directory.Build.targets`).
