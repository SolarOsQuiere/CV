namespace BlazorDocs.Models;

/// <summary>Datos de la factura de ejemplo.</summary>
public sealed class InvoiceModel
{
    public string Number { get; set; } = "F-2026-0001";
    public DateOnly Date { get; set; } = new(2026, 7, 23);
    public string CustomerName { get; set; } = "Cliente de Ejemplo, S.L.";
    public string CustomerAddress { get; set; } = "Calle Mayor 1, 31001 Pamplona";
    public List<InvoiceLine> Lines { get; set; } = [];

    public decimal Subtotal => Lines.Sum(l => l.Total);
    public decimal Tax => Math.Round(Subtotal * 0.21m, 2);
    public decimal Total => Subtotal + Tax;

    /// <summary>Factura con tres lineas de ejemplo.</summary>
    public static InvoiceModel Sample() => new()
    {
        Lines =
        [
            new InvoiceLine { Description = "Consultoria Blazor", Quantity = 10, UnitPrice = 75m },
            new InvoiceLine { Description = "Licencia SolarBlazorDocs", Quantity = 1, UnitPrice = 300m },
            new InvoiceLine { Description = "Soporte mensual", Quantity = 3, UnitPrice = 120m }
        ]
    };
}

public sealed class InvoiceLine
{
    public string Description { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Total => Quantity * UnitPrice;
}

/// <summary>Datos del certificado (diploma) de ejemplo.</summary>
public sealed class CertificateModel
{
    public string RecipientName { get; set; } = "Ana García López";
    public string CourseName { get; set; } = "Desarrollo con Blazor y .NET 11";
    public int Hours { get; set; } = 40;
    public DateOnly IssueDate { get; set; } = new(2026, 7, 23);
    public string Signatory { get; set; } = "Dirección de Formación";
}
