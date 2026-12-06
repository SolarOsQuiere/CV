using Microsoft.Extensions.DependencyInjection;

namespace SD;

/// <summary>
/// Una seccion publica de la web, para el selector de secciones. <paramref name="Href"/> es relativo al base href
/// (cadena vacia = portada del CV); <paramref name="Icon"/> son clases de Font Awesome.
/// </summary>
public record SiteSection(string Name, string Href, string Icon);

/// <summary>
/// Lista de secciones publicas que se enlazan entre si. La rellena el host (que es quien conoce todas las secciones);
/// las secciones solo la leen, asi que no dependen unas de otras. Las ocultas (Marina) no se registran.
/// </summary>
public sealed class SiteSectionCatalog(IEnumerable<SiteSection> sections)
{
    public IReadOnlyList<SiteSection> Sections { get; } = sections.ToList();
}

public static class SiteSectionCatalogExtensions
{
    public static IServiceCollection AddSiteSections(this IServiceCollection services, params SiteSection[] sections)
        => services.AddSingleton(new SiteSectionCatalog(sections));
}
