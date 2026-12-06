namespace SD;

/// <summary>Entrada del menu principal. <paramref name="Target"/> es el id de la seccion (sin <c>#</c>).</summary>
public record NavEntry(string Text, string Target, bool IsActive = false);
