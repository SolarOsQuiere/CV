namespace SD;

/// <summary>Opcion de un <see cref="SegmentedControl"/>: id estable, titulo y, opcional, una linea de ayuda.</summary>
public record SegmentOption(string Id, string Title, string? Subtitle = null);
