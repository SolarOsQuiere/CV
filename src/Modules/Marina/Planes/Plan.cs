namespace Marina.Planes;

/// <summary>Un plan pendiente: un papelito de la bolsa.</summary>
/// <param name="Titulo">Nombre del plan (lo que sale en grande).</param>
/// <param name="Descripcion">Una o dos frases con el plan.</param>
/// <param name="Icono">Clase de Font Awesome, p. ej. <c>fa-utensils</c> (se pinta con <c>fas</c>).</param>
/// <param name="Categoria">Etiqueta corta opcional (Comida, Viaje, Casa...).</param>
/// <param name="Hecho">Si es <c>true</c> el plan ya se hizo y no entra en la bolsa.</param>
/// <param name="Imagen">
/// Foto del plan hecho, relativa al base href (p. ej. <c>_content/Marina/planes/paseo-por-el-mar.webp</c>). En la vitrina se ve con marco
/// de polaroid y, al abrirlo, se revela la foto junto a su descripcion.
/// </param>
public record Plan(string Titulo, string Descripcion, string Icono = "fa-star", string? Categoria = null, bool Hecho = false, string? Imagen = null)
{
    /// <summary>Tiene foto asociada (solo se enseña cuando el plan esta hecho).</summary>
    public bool TieneImagen => !string.IsNullOrWhiteSpace(Imagen);
}
