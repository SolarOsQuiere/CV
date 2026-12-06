namespace Solar.Storybook.Infrastructure;

/// <summary>
/// Un contexto es una parte funcionalmente independiente de la web (estilo bounded context):
/// el sistema de diseno compartido o una de las "aplicaciones" que viven en el mismo frontal.
/// El contexto de una story se deduce del ensamblado de su componente: no hay que declararlo.
/// </summary>
public sealed record ContextInfo(string Key, string Name, string Project, string Tagline, string Description)
{
    public static IReadOnlyList<ContextInfo> All { get; } =
    [
        new("designsystem", "SD · Design System", "SD", "Núcleo compartido",
            "Design System oficial de toda la web: tokens, tipografías, iconos y todos los componentes compartidos (incluidos los del currículum). No sabe nada de ningún contexto."),

        new("marina", "Marina", "Marina", "Página de Marina",
            "Mini-aplicación independiente (planes, logros, red flags, scrabble). Se construye sobre el Design System.")
    ];

    public static ContextInfo ForProject(string? assemblyName)
        => All.FirstOrDefault(c => string.Equals(c.Project, assemblyName, StringComparison.OrdinalIgnoreCase)) ?? All[0];

    public static ContextInfo? Find(string key)
        => All.FirstOrDefault(c => c.Key == key);

    /// <summary>
    /// Carpeta del componente dentro del proyecto. Los espacios de nombres del Design System son planos (SD),
    /// asi que para ese contexto se usa la carpeta del nivel de Atomic Design (SD/Atoms); en las secciones, el espacio de nombres (Marina.Logros → Marina/Logros).
    /// </summary>
    public string Folder(Type component, StoryLevel level)
    {
        var resto = (component.Namespace ?? Project).Replace(Project, "").Trim('.');
        if (resto.Length == 0) { resto = level.ToString(); }
        return $"{Project}/{resto.Replace('.', '/')}";
    }
}
