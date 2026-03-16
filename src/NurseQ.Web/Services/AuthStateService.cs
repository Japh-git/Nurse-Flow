namespace NurseQ.Web.Services;

public class AuthStateService
{
    public LoginResponseDto? CurrentNurse { get; private set; }
    public bool IsAuthenticated => CurrentNurse != null;

    public event Action? OnAuthStateChanged;

    public void Login(LoginResponseDto nurse)
    {
        CurrentNurse = nurse;
        OnAuthStateChanged?.Invoke();
    }

    public void Logout()
    {
        CurrentNurse = null;
        OnAuthStateChanged?.Invoke();
    }
}
