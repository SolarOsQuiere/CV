using SD.Assets;
using SD;
using SD;

namespace Solar.Storybook.Infrastructure;

/// <summary>
/// Datos de ejemplo compartidos por las stories. Las imagenes son las reales de la web:
/// salen de <see cref="AssetPaths"/>, que apunta a los ficheros de SD.
/// </summary>
public static class Sample
{
    public const string Profile = AssetPaths.Profile;
    public const string LogoHiberus = AssetPaths.Logos.Hiberus;
    public const string LogoGnoss = AssetPaths.Logos.Gnoss;
    public const string LogoUniversidad = AssetPaths.Logos.Universidad;
    public const string LogoDocker = AssetPaths.Courses.Docker;

    public static readonly IReadOnlyList<string> Gallery = [.. AssetPaths.Gallery.Take(4)];

    public const string Lorem =
        "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.";

    public static readonly NavEntry[] Menu =
    [
        new("Inicio", "inicio", IsActive: true),
        new("Experiencia", "experiencia"),
        new("Educación", "educacion"),
        new("Cursos", "cursos"),
        new("Tecnologías", "tecnologias"),
        new("Sobre mí", "sobremi")
    ];

    public static readonly LanguageOption[] Languages = [new("es", "ES"), new("en", "EN")];

    public static readonly TechItem[] Lenguajes =
    [
        new("HTML · CSS · JS", ["devicon-html5-plain colored", "devicon-css3-plain colored", "devicon-javascript-plain colored"], "https://developer.mozilla.org"),
        new("C#", ["devicon-csharp-plain colored"], "https://learn.microsoft.com/dotnet/csharp"),
        new("SQL Server", ["devicon-microsoftsqlserver-plain colored"], "https://www.microsoft.com/sql-server")
    ];
}
