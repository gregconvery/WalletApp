using Microsoft.Extensions.Configuration;
using Refit;

namespace WalletApp.Services;

public class ApiService
{
    private readonly IApiService _apiClient;
    private readonly IConfiguration _configuration;

    public ApiService(IConfiguration configuration)
    {
        _configuration = configuration;
        var baseUrl = configuration["ApiSettings:BaseUrl"] ?? "https://api.example.com";
        _apiClient = RestService.For<IApiService>(new HttpClient { BaseAddress = new Uri(baseUrl) });
    }

    public async Task<T?> GetAsync<T>(string endpoint)
    {
        try
        {
            var response = await _apiClient.HealthCheckAsync();
            return default;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"API Error: {ex}");
            return default;
        }
    }
}
