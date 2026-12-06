# BlazorDocs

Sección pública de la web (`/BlazorDocs`) que presenta **SolarBlazorDocs**, la librería que convierte componentes Razor en documentos
imprimibles / PDF. Solo depende de `SD` (Design System) y de los paquetes `SolarBlazorDocs.Browser` / `.Abstractions` 11.0.0.

| Ruta | Contenido |
| --- | --- |
| `/BlazorDocs` | Presentación, ventajas, instalación y uso |
| `/BlazorDocs/Factura` | Demo editable de factura con vista previa en vivo |
| `/BlazorDocs/Certificado` | Demo de certificado apaisado |

## Estructura

- `Documents/`: contenido (`*Content`, se ve en pantalla) y documento (`*Document`, envuelto en `DocumentLayout`, es lo que se imprime), más `DocTexts` (textos es/en/fr/eu).
- `Components/DocToolbar`: idioma, orientación, imprimir y vista previa. Usa `IBrowserDocumentPrinter`.
- `Pages/`: las tres páginas. `BlazorDocsLayout`: cabecera del Design System con el selector de secciones.

## Notas

- El idioma del documento se pasa como parámetro `Culture` y se formatea con `CultureInfo` explícito: no cambia la cultura del resto de la web.
- Los estilos del documento van embebidos en su componente, porque el documento se imprime en un contexto aislado.
- Los motores PDF (Chromium) y Excel de la librería son de servidor y no se usan aquí (la web es WebAssembly).
