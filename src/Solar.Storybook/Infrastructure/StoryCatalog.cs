using System.Reflection;
using Microsoft.AspNetCore.Components;

namespace Solar.Storybook.Infrastructure;

/// <summary>Niveles de Atomic Design, de menor a mayor.</summary>
public enum StoryLevel
{
    Atoms,
    Molecules,
    Organisms,
    Templates
}

/// <summary>
/// Marca un componente <c>.razor</c> como story y lo coloca en su nivel de Atomic Design.
/// Se descubre solo (ver <see cref="StoryCatalog"/>); su contexto se deduce del ensamblado de <c>Component</c>: basta con crear el fichero y poner
/// <c>@attribute [Story(StoryLevel.Atoms, "Mi componente", Component = typeof(MiComponente))]</c>.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class StoryAttribute(StoryLevel level, string title) : Attribute
{
    public StoryLevel Level { get; } = level;
    public string Title { get; } = title;

    /// <summary>Que es y cuando usarlo.</summary>
    public string Description { get; init; } = "";

    /// <summary>Componente documentado: de el se lee la tabla de parametros.</summary>
    public Type? Component { get; init; }
}

public sealed record StoryEntry(string Id, ContextInfo Context, StoryLevel Level, string Title, string Description, Type StoryType, Type? Component)
{
    /// <summary>Como se escribe en una pagina: los del Design System llevan el prefijo del espacio de nombres (SD.Chip).</summary>
    public string DisplayName => Component is not null && Context.Project == "SD" ? $"SD.{Component.Name}" : Title;
}

/// <summary>Lista de stories del ensamblado, descubiertas por reflexion.</summary>
public static class StoryCatalog
{
    public static IReadOnlyList<StoryEntry> All { get; } = Discover();

    public static StoryEntry? Find(string? id)
        => All.FirstOrDefault(s => string.Equals(s.Id, id, StringComparison.OrdinalIgnoreCase));

    private static List<StoryEntry> Discover() =>
        typeof(StoryCatalog).Assembly.GetTypes()
            .Where(t => typeof(IComponent).IsAssignableFrom(t))
            .Select(t => (Type: t, Attr: t.GetCustomAttribute<StoryAttribute>()))
            .Where(x => x.Attr is not null)
            .Select(x =>
            {
                var contexto = ContextInfo.ForProject(x.Attr!.Component?.Assembly.GetName().Name);
                return new StoryEntry(
                    $"{contexto.Key}/{x.Attr.Level.ToString().ToLowerInvariant()}/{Slug(x.Attr.Title)}",
                    contexto, x.Attr.Level, x.Attr.Title, x.Attr.Description, x.Type, x.Attr.Component);
            })
            .OrderBy(s => Array.IndexOf(ContextInfo.All.ToArray(), s.Context)).ThenBy(s => s.Level)
            .ThenBy(s => s.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();

    private static string Slug(string text)
        => new string(text.ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray()).Trim('-');
}
