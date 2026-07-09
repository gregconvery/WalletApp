using Refit;

namespace WalletApp.Services;

public interface IApiService
{
    [Get("/api/health")]
    Task<ApiResponse<bool>> HealthCheckAsync();

    [Post("/api/auth/login")]
    Task<ApiResponse<AuthResponse>> LoginAsync([Body] LoginRequest request);

    [Post("/api/auth/logout")]
    Task<ApiResponse<bool>> LogoutAsync();

    [Get("/api/cards")]
    Task<ApiResponse<List<ApiCardDto>>> GetCardsAsync();

    [Post("/api/cards")]
    Task<ApiResponse<ApiCardDto>> AddCardAsync([Body] AddCardRequest request);

    [Put("/api/cards/{id}")]
    Task<ApiResponse<ApiCardDto>> UpdateCardAsync(int id, [Body] UpdateCardRequest request);

    [Delete("/api/cards/{id}")]
    Task<ApiResponse<bool>> DeleteCardAsync(int id);
}

public class AuthResponse
{
    public string? Token { get; set; }
    public string? RefreshToken { get; set; }
}

public class LoginRequest
{
    public string? Email { get; set; }
    public string? Password { get; set; }
}

public class AddCardRequest
{
    public string? Name { get; set; }
    public string? CardNumber { get; set; }
    public string? Brand { get; set; }
}

public class UpdateCardRequest
{
    public string? Name { get; set; }
    public int Points { get; set; }
}

public class ApiCardDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? CardNumber { get; set; }
    public string? Brand { get; set; }
    public int Points { get; set; }
}
