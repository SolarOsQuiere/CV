using System.Globalization;

namespace BlazorDocs.Documents;

/// <summary>
/// Textos de los documentos de ejemplo en cada idioma (es, en, fr, eu) y formato de fechas e importes segun la cultura.
/// El mismo documento se genera en el idioma elegido sin tocar la cultura del resto de la web.
/// </summary>
public static class DocTexts
{
    public static readonly IReadOnlyList<SD.SelectOption> Languages =
    [
        new("es-ES", "Español"),
        new("en-US", "English"),
        new("fr-FR", "Français"),
        new("eu-ES", "Euskara")
    ];

    private static readonly Dictionary<string, Dictionary<string, string>> Texts = new()
    {
        ["es"] = new()
        {
            ["Invoice"] = "Factura", ["Date"] = "Fecha", ["Description"] = "Descripción", ["Quantity"] = "Cantidad", ["Price"] = "Precio",
            ["Total"] = "Total", ["Subtotal"] = "Subtotal", ["Vat"] = "IVA",
            ["Certificate"] = "Certificado", ["Subtitle"] = "de aprovechamiento", ["CertifyThat"] = "Se certifica que",
            ["Completed"] = "ha superado con éxito el curso", ["DurationPrefix"] = "con una duración de", ["Hours"] = "horas",
            ["IssueDate"] = "Fecha de emisión", ["Signature"] = "Firma"
        },
        ["en"] = new()
        {
            ["Invoice"] = "Invoice", ["Date"] = "Date", ["Description"] = "Description", ["Quantity"] = "Quantity", ["Price"] = "Price",
            ["Total"] = "Total", ["Subtotal"] = "Subtotal", ["Vat"] = "VAT",
            ["Certificate"] = "Certificate", ["Subtitle"] = "of achievement", ["CertifyThat"] = "This certifies that",
            ["Completed"] = "has successfully completed the course", ["DurationPrefix"] = "with a duration of", ["Hours"] = "hours",
            ["IssueDate"] = "Issue date", ["Signature"] = "Signature"
        },
        ["fr"] = new()
        {
            ["Invoice"] = "Facture", ["Date"] = "Date", ["Description"] = "Description", ["Quantity"] = "Quantité", ["Price"] = "Prix",
            ["Total"] = "Total", ["Subtotal"] = "Sous-total", ["Vat"] = "TVA",
            ["Certificate"] = "Certificat", ["Subtitle"] = "de réussite", ["CertifyThat"] = "Ceci certifie que",
            ["Completed"] = "a réussi le cours", ["DurationPrefix"] = "d'une durée de", ["Hours"] = "heures",
            ["IssueDate"] = "Date d'émission", ["Signature"] = "Signature"
        },
        ["eu"] = new()
        {
            ["Invoice"] = "Faktura", ["Date"] = "Data", ["Description"] = "Deskribapena", ["Quantity"] = "Kopurua", ["Price"] = "Prezioa",
            ["Total"] = "Guztira", ["Subtotal"] = "Azpitotala", ["Vat"] = "BEZ",
            ["Certificate"] = "Ziurtagiria", ["Subtitle"] = "aprobetxamendukoa", ["CertifyThat"] = "Honek ziurtatzen du",
            ["Completed"] = "ikastaroa arrakastaz gainditu duela", ["DurationPrefix"] = "iraupena:", ["Hours"] = "ordu",
            ["IssueDate"] = "Jaulkitze data", ["Signature"] = "Sinadura"
        }
    };

    public static CultureInfo CultureOf(string? culture)
    {
        try { return CultureInfo.GetCultureInfo(string.IsNullOrWhiteSpace(culture) ? "es-ES" : culture); }
        catch (CultureNotFoundException) { return CultureInfo.GetCultureInfo("es-ES"); }
    }

    /// <summary>Texto de <paramref name="key"/> en el idioma de la cultura (castellano si no hay traduccion).</summary>
    public static string T(string? culture, string key)
    {
        var lang = CultureOf(culture).TwoLetterISOLanguageName;
        return (Texts.TryGetValue(lang, out var d) ? d : Texts["es"]).GetValueOrDefault(key, key);
    }
}
