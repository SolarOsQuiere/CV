using Microsoft.AspNetCore.Components;

namespace SD;

public partial class SectionTitle
{
    [Parameter, EditorRequired] public string Title { get; set; } = "";
}
