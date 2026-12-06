using Microsoft.Extensions.DependencyInjection;
using SolarBlazorDocs.Extensions;

namespace BlazorDocs;

/// <summary>Rutas del modulo (relativas al base href, igual que las plantillas de <c>@page</c>).</summary>
public static class BlazorDocsRoutes
{
    public const string Home = "/BlazorDocs";
    public const string Invoice = "/BlazorDocs/Factura";
    public const string Certificate = "/BlazorDocs/Certificado";

    /// <summary>Ids de las entradas del menu de la cabecera.</summary>
    public const string MenuHome = "inicio";
    public const string MenuInvoice = "factura";
    public const string MenuCertificate = "certificado";
}

/// <summary>Registro de los servicios del modulo en el contenedor del host.</summary>
public static class BlazorDocsModuleExtensions
{
    public static IServiceCollection AddBlazorDocsModule(this IServiceCollection services)
    {
        // SolarBlazorDocs (Blazor WebAssembly): renderizar componentes a HTML e imprimir / guardar como PDF en el cliente.
        services.AddSolarBlazorDocsBrowser();
        return services;
    }
}
