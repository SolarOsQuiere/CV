namespace CV.Pages.Marina.Planes;

/// <summary>Un plan pendiente: un papelito de la bolsa.</summary>
/// <param name="Titulo">Nombre del plan (lo que sale en grande).</param>
/// <param name="Descripcion">Una o dos frases con el plan.</param>
/// <param name="Icono">Clase de Font Awesome, p. ej. <c>fa-utensils</c> (se pinta con <c>fas</c>).</param>
/// <param name="Categoria">Etiqueta corta opcional (Comida, Viaje, Casa...).</param>
/// <param name="Hecho">Si es <c>true</c> el plan ya se hizo y no entra en la bolsa.</param>
public record Plan(string Titulo, string Descripcion, string Icono = "fa-star", string? Categoria = null, bool Hecho = false);
