using SD;

namespace Marina;

/// <summary>
/// Las fotos de la portada (<c>wwwroot/portada/</c>). Aqui se van anadiendo: ponles un pie con <c>caption</c>.
/// La fecha se infiere del nombre del fichero si lo lleva (<c>2026-11-23-paseo.webp</c>, <c>20261123_paseo.webp</c>)
/// y la galeria las ordena por ella; las que no tienen fecha van al final, en el orden de esta lista.
/// Pesan poco a proposito: webp, 1400 px de lado largo, calidad ~74.
/// </summary>
internal static class MarinaFotos
{
    private const string Carpeta = "_content/Marina/portada/";

    public static IReadOnlyList<PhotoItem> Todas { get; } =
    [
        Foto("portada-01.webp"),
        Foto("portada-02.webp"),
        Foto("portada-03.webp"),
        Foto("portada-04.webp"),
        Foto("portada-05.webp"),
        Foto("portada-06.webp"),
        Foto("portada-07.webp"),
        Foto("portada-08.webp"),
        Foto("portada-09.webp")
    ];

    private static PhotoItem Foto(string fichero, string? caption = null) => PhotoItem.FromFileName(Carpeta + fichero, caption);
}
