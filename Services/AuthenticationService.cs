namespace WalletApp.Services;

public class AuthenticationService : IAuthenticationService
{
    private const string TokenKey = "auth_token";
    private const string RefreshTokenKey = "refresh_token";
    private const string UserIdKey = "user_id";

    public async Task<bool> LoginAsync(string email, string password)
    {
        try
        {
            // TODO: Implement login logic with API
            // Store token securely
            var token = "sample_token";
            await SecureStorage.Default.SetAsync(TokenKey, token);
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Login error: {ex}");
            return false;
        }
    }

    public async Task<bool> LogoutAsync()
    {
        try
        {
            SecureStorage.Default.Remove(TokenKey);
            SecureStorage.Default.Remove(RefreshTokenKey);
            SecureStorage.Default.Remove(UserIdKey);
            return await Task.FromResult(true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Logout error: {ex}");
            return false;
        }
    }

    public async Task<bool> RegisterAsync(string email, string password, string name)
    {
        try
        {
            // TODO: Implement registration logic with API
            return await Task.FromResult(true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Register error: {ex}");
            return false;
        }
    }

    public async Task<bool> IsBiometricAvailableAsync()
    {
        try
        {
            return await BiometricAuthentication.Default.IsAvailableAsync();
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> AuthenticateWithBiometricAsync()
    {
        try
        {
            var result = await BiometricAuthentication.Default.AuthenticateAsync(
                new BiometricAuthenticationSettings
                {
                    Title = "Authenticate",
                    NegativeButtonText = "Cancel"
                });
            return result;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Biometric auth error: {ex}");
            return false;
        }
    }

    public async Task<string?> GetCurrentTokenAsync()
    {
        return await SecureStorage.Default.GetAsync(TokenKey);
    }
}
