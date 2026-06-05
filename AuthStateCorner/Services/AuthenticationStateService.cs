namespace AuthStateCorner.Services;

public sealed class AuthenticationStateService
{
    public bool IsAuthenticated { get; private set; }

    public event Action? AuthenticationStateChanged;

    public void LogIn()
    {
        if (IsAuthenticated)
        {
            return;
        }

        IsAuthenticated = true;
        AuthenticationStateChanged?.Invoke();
    }

    public void LogOut()
    {
        if (!IsAuthenticated)
        {
            return;
        }

        IsAuthenticated = false;
        AuthenticationStateChanged?.Invoke();
    }
}
