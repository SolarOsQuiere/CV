using System.Globalization;
using SD;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace CV.Shared.Components;

public partial class CultureSelector(NavigationManager Nav, IJSRuntime JS)
{
    private static readonly IReadOnlyList<LanguageOption> Idiomas = [new("es", "ES"), new("en", "EN")];

    private static string IdiomaActual =>
        CultureInfo.CurrentCulture.TwoLetterISOLanguageName == "es" ? "es" : "en";

    private void Cambiar(string codigo)
    {
        var js = (IJSInProcessRuntime)JS;
        js.InvokeVoid("blazorCulture.set", codigo);

        Nav.NavigateTo(Nav.Uri, forceLoad: true);
    }
}
