using SD;
using CV.Shared.Constants;
using CV.Shared.Resources;
using Microsoft.Extensions.Localization;

namespace CV.Pages;

public partial class Tecnologias(IStringLocalizer<TechnologiesRes> L, IStringLocalizer<CommonRes> Common)
{
    /// <summary>Categoria de tecnologias con su icono de cabecera.</summary>
    private record Categoria(string Titulo, string Icono, TechItem[] Items);

    private static readonly string[] _metodologias = ["Agile", "Scrum", "DDD & Clean Architecture", "SOLID"];

    private List<Categoria> _categorias = [];

    protected override void OnInitialized()
    {
        _categorias =
        [
            new(L["lenguagesProgramacion"], "fa-code",
            [
                new TechItem("HTML · CSS · JS", ["devicon-html5-plain colored", "devicon-css3-plain colored", "devicon-javascript-plain colored"], ExternalLinks.Tech.HtmlCssJs),
                new TechItem("C#", ["devicon-csharp-plain colored"], ExternalLinks.Tech.CSharp),
                new TechItem("SQL Server", ["devicon-microsoftsqlserver-plain colored"], ExternalLinks.Tech.SqlServer)
            ]),
            new("Frameworks", "fa-cubes",
            [
                new TechItem(".NET Core", ["devicon-dotnetcore-plain colored"], ExternalLinks.Tech.DotNet),
                new TechItem(".NET Framework", ["devicon-dot-net-plain colored"], ExternalLinks.Tech.DotNet),
                new TechItem("Blazor", ["devicon-blazor-original colored"], ExternalLinks.Tech.Blazor),
                new TechItem("MVC", ["fas fa-layer-group"], ExternalLinks.Tech.Mvc),
                new TechItem("EF Core", ["fas fa-database"], ExternalLinks.Tech.EfCore),
                new TechItem("Swagger", ["devicon-swagger-plain colored"], ExternalLinks.Tech.Swagger)
            ]),
            new(L["svcs"], "fa-code-branch",
            [
                new TechItem("Git", ["devicon-git-plain colored"], ExternalLinks.Tech.Git),
                new TechItem("GitHub", ["devicon-github-original"], ExternalLinks.Tech.GitHub),
                new TechItem("GitLab", ["devicon-gitlab-plain colored"], ExternalLinks.Tech.GitLab)
            ]),
            new("QA, CI / CD", "fa-sync-alt",
            [
                new TechItem("Jenkins", ["devicon-jenkins-plain colored"], ExternalLinks.Tech.Jenkins),
                new TechItem("Docker", ["devicon-docker-plain colored"], ExternalLinks.Tech.Docker),
                new TechItem("SonarQube", ["devicon-sonarqube-original colored"], ExternalLinks.Tech.SonarQube),
                new TechItem("Podman", ["devicon-podman-plain colored"], ExternalLinks.Tech.Podman)
            ])
        ];
    }
}
