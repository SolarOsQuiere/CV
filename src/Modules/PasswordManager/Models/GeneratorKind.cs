namespace PasswordManager.Models;

/// <summary>Que se calcula: una clave de texto o un PIN numerico.</summary>
public enum GeneratorKind
{
    Password,
    NumericCode
}

/// <summary>Limites y textos de cada tipo de generador.</summary>
public sealed record GeneratorProfile(
    GeneratorKind Kind,
    string QueryValue,
    string Title,
    string Summary,
    string LengthLabel,
    string LengthHint,
    string GenerateLabel,
    string LengthRangeError,
    int MinLength,
    int MaxLength,
    int DefaultLength,
    string[] Features)
{
    public static GeneratorProfile Password { get; } = new(
        GeneratorKind.Password, "clave", "Generador de clave",
        "Genera una contraseña completa con mayúscula, minúscula, número y símbolo, de 15 a 128 caracteres.",
        "Longitud deseada", "Obligatoria. Debe estar entre 15 y 128 caracteres.", "Generar clave",
        "La longitud debe estar entre 15 y 128 caracteres.",
        15, 128, 20,
        ["Clave de texto", "Longitud variable", "Misma entrada, misma clave", "De 15 a 128 caracteres"]);

    public static GeneratorProfile NumericCode { get; } = new(
        GeneratorKind.NumericCode, "codigo", "Código numérico",
        "Obtén un PIN numérico reproducible con la longitud que necesites, de 4 a 16 dígitos.",
        "Longitud del PIN", "Obligatoria. Debe estar entre 4 y 16 dígitos.", "Generar código",
        "La longitud del PIN debe estar entre 4 y 16 dígitos.",
        4, 16, 8,
        ["Dígitos numéricos", "Longitud variable", "Misma entrada, mismo PIN", "De 4 a 16 dígitos"]);

    public static GeneratorProfile For(GeneratorKind kind) => kind == GeneratorKind.NumericCode ? NumericCode : Password;

    /// <summary>Valor de <c>?tool=</c>: "codigo" abre el PIN; cualquier otro, la clave.</summary>
    public static GeneratorProfile FromQuery(string? tool)
        => string.Equals(tool?.Trim(), NumericCode.QueryValue, StringComparison.OrdinalIgnoreCase)
           || string.Equals(tool?.Trim(), "numeric-code", StringComparison.OrdinalIgnoreCase)
            ? NumericCode
            : Password;
}
