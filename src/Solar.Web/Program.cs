using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using CV;
using SD;
using PasswordManager;
using BlazorDocs;
using Solar.Web;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services
    .AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddLocalization();

// Cada seccion (contexto) registra aqui sus servicios.
// Secciones publicas que se enlazan entre si (Marina es oculta y no se enlaza). Href relativo al base href.
builder.Services.AddSiteSections(
    new SiteSection("CV", "", "far fa-id-card"),
    new SiteSection("PasswordManager", "PasswordManager", "fas fa-key"),
    new SiteSection("SolarBlazorDocs", "BlazorDocs", "fas fa-file-pdf"));

builder.Services.AddCvSection();
builder.Services.AddPasswordManagerSection();
builder.Services.AddBlazorDocsModule();

var app = builder.Build();
await app.SetDefaultCulture();

await app.RunAsync();
