namespace SD;

/// <summary>Vinculo de contacto. Sin <paramref name="Label"/> se pinta solo el icono (redes sociales).</summary>
public record ContactLink(string Href, string Icon, string AriaLabel, string? Label = null, bool External = false);
