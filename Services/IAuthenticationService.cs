namespace WalletApp.Services;

public interface IAuthenticationService
{
    Task<bool> LoginAsync(string email, string password);
    Task<bool> LogoutAsync();
    Task<bool> RegisterAsync(string email, string password, string name);
    Task<bool> IsBiometricAvailableAsync();
    Task<bool> AuthenticateWithBiometricAsync();
    Task<string?> GetCurrentTokenAsync();
}
