using SD;
using Microsoft.AspNetCore.Components;

namespace SD;

public partial class LanguageSwitch
{
    [Parameter, EditorRequired] public IReadOnlyList<LanguageOption> Languages { get; set; } = [];

    /// <summary>Codigo del idioma activo.</summary>
    [Parameter] public string Current { get; set; } = "";

    [Parameter] public string Label { get; set; } = "Language";

    /// <summary>Se dispara con el codigo del idioma elegido (no con el que ya esta activo).</summary>
    [Parameter] public EventCallback<string> OnChange { get; set; }

    private Task Cambiar(string codigo)
        => codigo == Current ? Task.CompletedTask : OnChange.InvokeAsync(codigo);
}
