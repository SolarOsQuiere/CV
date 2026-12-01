namespace CV.Shared.Constants;

/// <summary>Rutas (relativas al <c>base href</c>) de las imagenes de <c>wwwroot/assets</c>.</summary>
public static class AssetPaths
{
    private const string Img = "assets/img/";
    private const string Icons = "assets/icons/";
    private const string CourseIcons = Icons + "cursos/";

    public const string Profile = Img + "profile.webp";

    /// <summary>Logos de empresas y centros de estudio.</summary>
    public static class Logos
    {
        public const string Hiberus = Img + "logoHiberus.webp";
        public const string Gnoss = Img + "logoGnoss.webp";
        public const string Universidad = Img + "logoUniversidad.webp";
        public const string Instituto = Img + "logoInstituto.webp";
        public const string Conservatorio = Img + "logoConservatorio.webp";
    }

    /// <summary>Logos de las entidades que emiten los cursos.</summary>
    public static class Courses
    {
        public const string Docker = Icons + "docker.webp";
        public const string CampusMvp = CourseIcons + "campusmvp.webp";
        public const string Pue = CourseIcons + "pue.webp";
        public const string LaRioja = CourseIcons + "gobrioja.webp";
        public const string AzureFundamentals = CourseIcons + "azurefundamentals.webp";
        public const string GoogleActivate = CourseIcons + "googleactivate.webp";
    }

    /// <summary>Fotos de la galeria de "Sobre mi", en el orden en que se muestran.</summary>
    public static readonly IReadOnlyList<string> Gallery =
    [
        Img + "personales/d.webp",
        Img + "personales/c.webp",
        Img + "personales/a.webp",
        Img + "personales/b.webp",
        Img + "personales/e.webp",
        Img + "personales/f.webp",
        Img + "personales/g.jpeg",
        Img + "personales/h.webp"
    ];
}
