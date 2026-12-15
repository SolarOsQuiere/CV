using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Marina.Planes;

public partial class PlanesPanel : IDisposable
{
    private enum Fase { Esperando, Agitando, Saliendo, Abierta }

    /// <summary>Las dos vistas: la vitrina con todos los planes (puertas, peanas y fotos) y la bolsa al azar (con la galleta).</summary>
    private enum Vista { Vitrina, Bolsa }

    /// <summary>Lo que dura la caida de la bolsa al entrar.</summary>
    private const int EntradaMs = 1300;

    /// <summary>Lo que se agita la bolsa antes de que salga la galleta.</summary>
    private const int AgitarMs = 1300;

    /// <summary>Lo que tarda la galleta en salir, girar y partirse.</summary>
    private const int SalirMs = 1300;

    /// <summary>Se lanza al volver (boton, fondo o tecla Escape).</summary>
    [Parameter] public EventCallback OnCerrar { get; set; }

    private readonly CancellationTokenSource _cancelar = new();
    private ElementReference _panel;

    /// <summary>Los papelitos que quedan en la bolsa (se sacan sin reponer hasta que se vacia).</summary>
    private readonly List<Plan> _bolsa = [];

    /// <summary>Los que ya han salido, por orden.</summary>
    private readonly List<Plan> _sacados = [];

    private Plan? _actual;
    private Fase _fase = Fase.Esperando;
    private bool _entrando = true;

    /// <summary>Se esta releyendo un plan que ya salio: se muestra sin repetir la animacion.</summary>
    private bool _estatica;

    /// <summary>Cuenta de tiradas: como clave del elemento, reinicia la animacion de la galleta en cada una.</summary>
    private int _tirada;

    private Vista _vista = Vista.Vitrina;

    // ---- Vitrina ----
    private bool _vitrinaAbierta;
    private Plan? _seleccionado;
    private bool _fichaAbierta;
    private bool _fotoAbierta;

    /// <summary>Objetos que caben en cada balda.</summary>
    private const int PorBalda = 3;

    /// <summary>Grupos de la vitrina: pendientes y hechos, cada uno troceado en baldas.</summary>
    private static IEnumerable<(string Titulo, bool Hecho, IReadOnlyList<IReadOnlyList<Plan>> Baldas)> Grupos()
    {
        foreach (var (titulo, hecho) in new[] { ("Pendientes", false), ("Hechos", true) })
        {
            var planes = MarinaPlanes.Todos.Where(p => p.Hecho == hecho).ToList();
            if (planes.Count > 0)
            {
                yield return (titulo, hecho, [.. planes.Chunk(PorBalda).Select(c => (IReadOnlyList<Plan>)c)]);
            }
        }
    }

    private static string Etiqueta(Plan plan) => plan.Hecho ? $"{plan.Titulo} (hecho)" : plan.Titulo;

    private void AbrirVitrina() => _vitrinaAbierta = true;

    private void Elegir(Plan plan)
    {
        _seleccionado = plan;
        _fichaAbierta = true;
        _fotoAbierta = false;
    }

    private void CerrarFicha() => _fichaAbierta = false;

    private void AbrirFoto() => _fotoAbierta = true;

    private void CerrarFoto() => _fotoAbierta = false;

    private void MoverSeleccion(int paso)
    {
        var todos = MarinaPlanes.Todos;
        var actual = _seleccionado is null ? 0 : todos.ToList().IndexOf(_seleccionado);
        _seleccionado = todos[(actual + paso + todos.Count) % todos.Count];
        _fotoAbierta = false;
    }

    private void Anterior() => MoverSeleccion(-1);

    private void Siguiente() => MoverSeleccion(+1);

    /// <summary>Planes que aun no se han hecho, en el orden de <see cref="MarinaPlanes"/>.</summary>
    private static IReadOnlyList<Plan> Pendientes => [.. MarinaPlanes.Todos.Where(p => !p.Hecho)];

    private static IReadOnlyList<Plan> Hechos => [.. MarinaPlanes.Todos.Where(p => p.Hecho)];

    /// <summary>Cambia de vista. La bolsa conserva su estado (lo que queda y lo sacado) al volver.</summary>
    private void CambiarVista(Vista vista) => _vista = vista;

    private static readonly IReadOnlyList<SD.SegmentOption> _opcionesVista =
    [
        new(nameof(Vista.Vitrina), "Vitrina"),
        new(nameof(Vista.Bolsa), "Bolsa al azar")
    ];

    private void ElegirVista(string id) => CambiarVista(Enum.Parse<Vista>(id));

    private Task Cerrar() => OnCerrar.InvokeAsync();

    private bool Ocupado => _fase is Fase.Agitando or Fase.Saliendo;

    private bool Vacia => _bolsa.Count == 0;

    private string Mensaje => _fase switch
    {
        Fase.Agitando => "Removiendo los papelitos…",
        Fase.Saliendo => "¡Ahí sale uno!",
        Fase.Abierta when Vacia => "Ese era el último. La bolsa se ha quedado vacía.",
        Fase.Abierta => "Este es el plan. ¿Lo hacemos?",
        _ when Vacia && _sacados.Count == 0 => "No hay planes pendientes: añádelos en MarinaPlanes.cs.",
        _ when Vacia => "La bolsa está vacía: ya han salido todos los planes.",
        _ when _entrando => "",
        _ => "Pulsa la bolsa para sacar un plan al azar."
    };

    protected override void OnInitialized() => Rellenar();

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender)
        {
            return;
        }

        await _panel.FocusAsync();
        _ = TerminarEntradaAsync();
    }

    /// <summary>Mete en la bolsa todos los planes que aun no se han hecho.</summary>
    private void Rellenar()
    {
        _bolsa.Clear();
        _bolsa.AddRange(MarinaPlanes.Todos.Where(p => !p.Hecho));
        _actual = null;
        _fase = Fase.Esperando;
        _estatica = false;
    }

    private async Task TerminarEntradaAsync()
    {
        try
        {
            await Task.Delay(EntradaMs, _cancelar.Token);
            _entrando = false;
            await InvokeAsync(StateHasChanged);
        }
        catch (OperationCanceledException)
        {
            // Se ha vuelto antes de terminar.
        }
    }

    /// <summary>Saca un papelito al azar: la bolsa se agita, sale la galleta y se parte para dejar ver el plan.</summary>
    private async Task SacarAsync()
    {
        if (Ocupado || Vacia)
        {
            return;
        }

        var indice = Random.Shared.Next(_bolsa.Count);
        var plan = _bolsa[indice];
        _bolsa.RemoveAt(indice);

        _actual = null;
        _estatica = false;
        _fase = Fase.Agitando;

        try
        {
            await Task.Delay(AgitarMs, _cancelar.Token);

            _actual = plan;
            _tirada++;
            _fase = Fase.Saliendo;
            StateHasChanged();

            await Task.Delay(SalirMs, _cancelar.Token);

            _sacados.Add(plan);
            _fase = Fase.Abierta;
        }
        catch (OperationCanceledException)
        {
            // Se ha vuelto antes de terminar.
        }
    }

    /// <summary>Vuelve a mostrar un plan que ya salio (sin agitar la bolsa).</summary>
    private void Releer(Plan plan)
    {
        if (Ocupado)
        {
            return;
        }

        _actual = plan;
        _tirada++;
        _estatica = true;
        _fase = Fase.Abierta;
    }

    /// <summary>Escape cierra primero la foto, luego la ficha y por ultimo el panel.</summary>
    private Task Teclado(KeyboardEventArgs e)
    {
        if (e.Key != "Escape")
        {
            return Task.CompletedTask;
        }

        if (_fotoAbierta)
        {
            _fotoAbierta = false;
            return Task.CompletedTask;
        }

        if (_fichaAbierta)
        {
            _fichaAbierta = false;
            return Task.CompletedTask;
        }

        return OnCerrar.InvokeAsync();
    }

    /// <summary>Posicion, tamano y tiempos de cada farolillo (reparto fijo, sin azar).</summary>
    private static string EstiloFarol(int i) =>
        $"--x: {N(6 + i * 15.3 % 90)}%; --y: {N(4 + i * 11 % 26)}vh; --s: {N(2.2 + i * 0.7 % 1.8)}rem; --d: {N(3.2 + i * 0.6 % 2.4)}s; --t: {N(-(i * 0.9) % 3)}s";

    private static string N(double valor) => valor.ToString("0.##", CultureInfo.InvariantCulture);

    public void Dispose()
    {
        _cancelar.Cancel();
        _cancelar.Dispose();
    }
}
