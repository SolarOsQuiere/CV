using Microsoft.Extensions.DependencyInjection;
using CV.Shared.Services.Menu;
using SolarBlazorDocs.Extensions;

namespace CV;

/// <summary>Registro de los servicios de la seccion CV en el contenedor del host.</summary>
public static class CvSectionExtensions
{
    public static IServiceCollection AddCvSection(this IServiceCollection services)
    {
        services.AddSingleton<MenuService>();

        // SolarBlazorDocs (soporte Blazor WebAssembly): renderizar componentes a HTML e imprimir/PDF en cliente.
        services.AddSolarBlazorDocsBrowser();

        return services;
    }
}
