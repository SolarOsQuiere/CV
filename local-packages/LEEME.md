# Paquetes locales

`SolarBlazorDocs.Abstractions` y `SolarBlazorDocs.Browser` en su versión **11.0.0** (net11), generados desde el repositorio de la librería
(`SolarBlazorDocs`, `dotnet build -c Release`, que deja los `.nupkg` en su carpeta `artifacts`).

Este directorio es un feed NuGet local (ver `nuget.config`) para que el módulo `BlazorDocs` y el módulo `CV` compilen, también en GitHub Actions,
mientras la versión 11.0.0 no esté publicada en el feed oficial. **Cuando se publique, se puede borrar esta carpeta y la entrada `local` de `nuget.config`.**
