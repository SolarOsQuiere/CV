using SD;
using Microsoft.AspNetCore.Components;

namespace SD;

public partial class SiteHeader
{
    private bool _abierto;

    [Parameter] public string BrandName { get; set; } = "";
    [Parameter] public string BrandPhoto { get; set; } = "";

    /// <summary>Icono de marca (clases de Font Awesome) para cuando no hay foto.</summary>
    [Parameter] public string BrandIcon { get; set; } = "";

    /// <summary>Id de la seccion a la que lleva la marca.</summary>
    [Parameter] public string BrandTarget { get; set; } = "";

    [Parameter] public IReadOnlyList<NavEntry> Items { get; set; } = [];

    /// <summary>Etiqueta accesible del boton de menu (movil).</summary>
    [Parameter] public string MenuLabel { get; set; } = "Menu";

    /// <summary>Se dispara con el id de la seccion elegida.</summary>
    [Parameter] public EventCallback<string> OnNavigate { get; set; }

    /// <summary>Zona derecha de la cabecera.</summary>
    [Parameter] public RenderFragment? Tools { get; set; }

    private Task Navegar(string destino)
    {
        _abierto = false;
        return OnNavigate.InvokeAsync(destino);
    }
}
