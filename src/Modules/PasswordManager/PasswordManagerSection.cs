using Microsoft.Extensions.DependencyInjection;
using PasswordManager.Services;

namespace PasswordManager;

/// <summary>Rutas de la seccion (relativas al base href, igual que las plantillas de <c>@page</c>).</summary>
public static class PasswordManagerRoutes
{
    public const string Generator = "/PasswordManager";
    public const string Documentation = "/PasswordManager/Documentacion";

    /// <summary>Ids de las entradas del menu de la cabecera.</summary>
    public const string MenuPassword = "clave";
    public const string MenuNumericCode = "codigo";
    public const string MenuDocumentation = "documentacion";
}

/// <summary>Registro de los servicios de la seccion en el contenedor del host.</summary>
public static class PasswordManagerSectionExtensions
{
    public static IServiceCollection AddPasswordManagerSection(this IServiceCollection services)
    {
        services.AddScoped<TextVisibilityService>();
        services.AddScoped<DeterministicSecretService>();
        return services;
    }
}
