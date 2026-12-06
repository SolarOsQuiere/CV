using Solar.Storybook;

// Storybook en Blazor Server: carga al instante (sin descargar .NET al navegador). Solo es una herramienta de desarrollo.
var builder = WebApplication.CreateBuilder(args);
// Herramienta de desarrollo: sirve siempre los assets de las librerias (_content/SD, ...) aunque no sea Development.
builder.WebHost.UseStaticWebAssets();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
