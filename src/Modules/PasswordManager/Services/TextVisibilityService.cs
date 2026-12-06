namespace PasswordManager.Services;

/// <summary>Si los campos y resultados se ven o se ocultan (modo privacidad). Compartido por toda la seccion.</summary>
public sealed class TextVisibilityService
{
    public bool IsVisible { get; private set; } = true;

    public event Action? Changed;

    public void Toggle()
    {
        IsVisible = !IsVisible;
        Changed?.Invoke();
    }
}
