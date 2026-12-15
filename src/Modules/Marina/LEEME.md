# Contexto Marina (pagina oculta)

`Marina` es un sección independiente (ver `../README.md`): una Razor Class Library que solo depende de `SD`.
Todo lo de esta pagina esta en **este proyecto**; sus ficheros estaticos se sirven como `_content/Marina/...`. No hay ningun
enlace a ella desde el resto de la web: solo se llega escribiendo `/CV/Marina`. El host (`src/Solar.Web`) la monta anadiendo su ensamblado
al `Router` (`AdditionalAssemblies`, en `App.razor`). Sus componentes se ven en el Storybook, en el contexto **Marina**

## Que hay aqui

| Archivo | Para que sirve |
|---|---|
| `MarinaPage.razor` / `.cs` / `.css` | La portada: retrato, galeria de fotos (`SD.PhotoWall`) y barra de accesos (planes, logros) |
| `MarinaFotos.cs` | **Las fotos de la galeria** (`wwwroot/portada/*.webp`, ordenadas por fecha si el nombre la lleva) |
| `MarinaConfig.cs` | Ruta y foto principal |
| `MarinaLogros.cs` | **La coleccion de logros: aqui se va rellenando** |
| `Logros/` | La vitrina de logros (`LogrosPanel`: mueble de madera con puertas de cristal que se abren en 3D, objetos sobre peanas y ficha de detalle) y el modelo `Logro` |
| `MarinaPlanes.cs` | **La lista de planes pendientes** (los papelitos de la bolsa) |
| `Planes/` | La vitrina de planes y la bolsa con galleta de la suerte (`PlanesPanel`) y el modelo `Plan` |
| `BlankLayout.razor` | Layout sin cabecera ni menu (solo lo usa esta pagina) |
| `wwwroot/marina.webp` | La foto |

## La vitrina

El boton de la pagina te lleva **de viaje** a la vitrina: un salto en el tiempo (rayos, anillos y destello; se salta pulsando
en cualquier sitio) que termina en una sala de museo. Al pulsar el cristal (o con Enter) las puertas giran y se enciende la luz.
Cada logro es un objeto sobre su peana; al elegirlo (clic o flechas izquierda/derecha) la ficha de abajo lo muestra en detalle.
Escape vuelve. Todo es CSS y C#, sin JavaScript propio.

## Animacion de cada logro

Al pulsar un logro desbloqueado se lanza una animacion a pantalla completa (~5 s) segun su `Efecto`.
Los efectos estan en `Logros/EfectosLogro.cs` (generacion) y `Logros/LogrosPanel.razor.css` (animaciones):
`Verduras` (cocina), `Palabras` (ingles), `Sueno`, `Tiempo`, `Corazones`, `Estrellas`, `Notas`, `Flashes`, `Titanes` (Attack on Titan), `JuegosDeMesa`, `Consola` (PowerShell y calaveras), `Elogio` (un cumplido), `Millon` (el millon de segundos) y `Confeti` (por defecto).
Los logros **bloqueados no tienen ninguna animacion**: al pulsarlos solo se ve su ficha; el efecto y el movimiento al pasar el raton son solo de los desbloqueados.

## Como rellenar los logros

Edita `MarinaLogros.cs`: anade un `Logro` a la lista. Con `Conseguido: true` queda
desbloqueado; con `Desbloqueo: <fecha>` se muestra la fecha y, si es futura, se desbloquea solo cuando llegue.
Con `Efecto: EfectoLogro.X` eliges la animacion al pulsarlo.

## Planes pendientes (la bolsa)

El boton "Planes" abre una bolsa de tela: al entrar cae y rebota; al pulsarla se agita, sale una **galleta de la suerte**, gira, se parte en dos con chispas
y despliega un papel con el plan. Los planes salen **al azar y sin repetir** hasta que la bolsa se vacia (entonces "Volver a llenar la bolsa"). Debajo
quedan los ya sacados, que se pueden volver a leer. Todo es CSS y C#, sin JavaScript propio.

- `MarinaPlanes.cs`: **la lista de planes**, donde se va rellenando. Con `Hecho: true` un plan deja de salir de la bolsa.
- `Planes/`: `PlanesPanel` (la escena: farolillos, bolsa, galleta y papel) y `Plan` (modelo: titulo, descripcion, icono de Font Awesome, categoria y si esta hecho).

## Como eliminar la pagina

1. Borra la carpeta `src/Marina/`.
2. Quita su `ProjectReference` de `src/Solar.Web/Solar.Web.csproj`, el ensamblado de `_secciones` en `src/Solar.Web/App.razor` y su entrada en `CV.slnx`.
3. Quita `Marina` de `ContextProjects` en `src/Directory.Build.targets`, de `Solar.Storybook.csproj` y de `ContextInfo.All` (Storybook).

Ninguna otra parte del codigo la referencia.
