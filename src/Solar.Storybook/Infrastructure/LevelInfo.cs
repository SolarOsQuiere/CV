namespace Solar.Storybook.Infrastructure;

/// <summary>Texto didactico de cada nivel de Atomic Design (se muestra en la portada y en el menu).</summary>
public sealed record LevelInfo(StoryLevel Level, string Name, string Tagline, string Description, string Rule)
{
    public static IReadOnlyList<LevelInfo> All { get; } =
    [
        new(StoryLevel.Atoms, "Átomos", "Piezas indivisibles",
            "Los elementos mínimos de la interfaz: un botón, un icono, una etiqueta, un título. Solos no hacen gran cosa, pero todo lo demás se construye con ellos.",
            "No contienen otros componentes del sistema (salvo otros átomos de apoyo, como Icon). No conocen datos ni servicios."),

        new(StoryLevel.Molecules, "Moléculas", "Grupos pequeños con un propósito",
            "Combinan unos pocos átomos para formar una unidad que ya significa algo: un icono con título, una lista de etiquetas, una tarjeta de curso.",
            "Hacen UNA cosa. Reciben todo por parámetros y avisan con EventCallback."),

        new(StoryLevel.Organisms, "Organismos", "Bloques completos de la interfaz",
            "Agrupan moléculas y átomos en una sección reconocible: la cabecera, la portada, una línea de tiempo, una tarjeta de proyecto.",
            "Pueden tener estado de UI (menú abierto, foto ampliada), pero no datos reales ni navegación: eso lo decide la página."),

        new(StoryLevel.Templates, "Plantillas", "Estructura de página sin contenido real",
            "Colocan organismos y moléculas en un esqueleto: dónde va la cabecera, cómo se titula una sección. Definen el layout con huecos (RenderFragment).",
            "Se ven con contenido de relleno. La página real (en CV) las rellena con datos y textos traducidos.")
    ];

    public static LevelInfo For(StoryLevel level) => All.First(l => l.Level == level);
}
