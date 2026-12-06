using SD;
using CV.Shared.Constants;
using CV.Shared.Services.Menu;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace CV.Shared.Components.Menu;

public partial class AppHeader(MenuService MenuService, IJSRuntime JS, NavigationManager Nav) : IDisposable
{
    private IReadOnlyList<NavEntry> Entradas =>
        MenuService.MenuItems.Select(i => new NavEntry(i.Text, i.Href, i.IsActive)).ToList();

    protected override void OnInitialized() => MenuService.OnChange += StateHasChanged;

    private async Task Ir(string destino)
    {
        var item = MenuService.MenuItems.First(i => i.Href == destino);
        MenuService.CambiarPagina(item);

        // Si la pagina actual no tiene carrusel (p. ej. la 404), se navega a la pagina principal en esa seccion.
        var enCarrusel = await JS.InvokeAsync<bool>("cvNav.scrollTo", item.Href);
        if (!enCarrusel)
        {
            Nav.NavigateTo(AppRoutes.RelativeRouteFor(item.Href));
        }
    }

    public void Dispose() => MenuService.OnChange -= StateHasChanged;
}
