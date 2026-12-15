using Marina.Logros;

namespace Marina;

/// <summary>Portada de Marina: galeria de fotos y accesos a los paneles (planes y logros).</summary>
public partial class MarinaPage
{
    private bool _planesAbiertos;
    private bool _logrosAbiertos;

    private static IReadOnlyList<Logro> Logros => MarinaLogros.Todos;
    private int NumDesbloqueados => Logros.Count(l => l.EstaDesbloqueado(DateTimeOffset.UtcNow));

    /// <summary>Planes que aun estan en la bolsa (los que no se han hecho).</summary>
    private static int NumPlanes => MarinaPlanes.Todos.Count(p => !p.Hecho);

    private void AbrirLogros() => _logrosAbiertos = true;

    private void CerrarLogros() => _logrosAbiertos = false;

    private void AbrirPlanes() => _planesAbiertos = true;

    private void CerrarPlanes() => _planesAbiertos = false;
}
