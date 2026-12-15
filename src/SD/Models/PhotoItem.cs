using System.Globalization;
using System.Text.RegularExpressions;

namespace SD;

/// <summary>
/// Foto de un <see cref="PhotoWall"/>: ruta, texto alternativo/pie y fecha (opcional).
/// Si no se indica fecha, <see cref="FromFileName"/> la infiere del nombre del fichero.
/// </summary>
public partial record PhotoItem(string Src, string? Caption = null, DateOnly? Date = null)
{
    /// <summary>
    /// Crea la foto infiriendo la fecha del nombre del fichero: <c>2026-11-23-paseo.webp</c>, <c>20261123_paseo.webp</c>
    /// o <c>IMG-20261123-WA0001.webp</c>. Sin fecha en el nombre, queda sin fecha.
    /// </summary>
    public static PhotoItem FromFileName(string src, string? caption = null) => new(src, caption, DateFromName(src));

    /// <summary>Fecha contenida en un nombre de fichero (formatos yyyy-MM-dd, yyyy_MM_dd y yyyyMMdd), o null.</summary>
    public static DateOnly? DateFromName(string path)
    {
        var name = Path.GetFileNameWithoutExtension(path);
        var m = FechaEnNombre().Match(name);
        if (!m.Success)
        {
            return null;
        }

        var texto = $"{m.Groups["y"].Value}{m.Groups["m"].Value}{m.Groups["d"].Value}";
        return DateOnly.TryParseExact(texto, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fecha) ? fecha : null;
    }

    [GeneratedRegex(@"(?<![\d])(?<y>20\d{2})[-_]?(?<m>0[1-9]|1[0-2])[-_]?(?<d>0[1-9]|[12]\d|3[01])(?![\d])")]
    private static partial Regex FechaEnNombre();
}
