using SD;
using SD;
using CV.Shared.Constants;
using CV.Shared.Resources;
using CV.Shared.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace CV.Pages;

public partial class Inicio(IStringLocalizer<HeroRes> L, IStringLocalizer<CommonRes> Common)
{
    /// <summary>Muestra los botones de accion (PDF / contacto). Desactivado en el documento imprimible.</summary>
    [Parameter] public bool ShowActions { get; set; }

    private static readonly string[] Stack = ["C#", ".NET", "Blazor", "SQL", "Docker", "Jenkins", "SonarQube"];

    private static readonly ContactLink[] Redes =
    [
        new(ExternalLinks.Social.LinkedIn, "fab fa-linkedin-in", "LinkedIn", External: true),
        new(ExternalLinks.Social.GitHub, "fab fa-github", "GitHub", External: true),
        new(ExternalLinks.Social.StackOverflow, "fab fa-stack-overflow", "Stack Overflow", External: true)
    ];

    private IEnumerable<string> Parrafos => [L["descripcionPersonal1"], L["descripcionPersonal2"]];

    private IEnumerable<HeroStat> Datos =>
    [
        new(ExperienciaTotal, L["hero_stat_exp"]),
        new("ES · EN", L["hero_stat_idiomas"]),
        new(".NET", L["hero_stat_stack"])
    ];

    private IEnumerable<ContactLink> Contacto =>
        [new(ExternalLinks.Contact.MailTo, "far fa-envelope", ExternalLinks.Contact.Email, ExternalLinks.Contact.Email), .. Redes];

    /// <summary>Suma de todos los periodos de la seccion de experiencia, p. ej. "5 años 5 meses".</summary>
    private string ExperienciaTotal
    {
        get
        {
            var total = PeriodosExperiencia.TotalMeses(DateTime.Today);
            var anios = total / 12;
            var meses = total % 12;

            var texto = $"{anios} {Common[anios == 1 ? "year" : "years"]}";
            if (meses > 0)
            {
                texto += $" {meses} {Common[meses == 1 ? "mes" : "meses"]}";
            }
            return texto;
        }
    }
}
