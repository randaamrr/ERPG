using System.Net.Http.Json;
using System.Net.Http.Headers;
using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class ProductService
{
    private readonly HttpClient _httpClient;

    public ProductService()
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (_, _, _, _) => true
        };

        _httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(ApiConfig.BaseUrl),
            Timeout = TimeSpan.FromSeconds(20)
        };
    }

    private void SetAuthHeader()
    {
        var token = Preferences.Get("AuthToken", string.Empty);
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        try
        {
            SetAuthHeader();
            var products = await _httpClient.GetFromJsonAsync<List<Product>>("api/products");
            return products ?? new List<Product>();
        }
        catch
        {
            return new List<Product>();
        }
    }

    public async Task<bool> AddProductAsync(CreateProductRequest request, string categoryName)
    {
        try
        {
            SetAuthHeader();
            var response = await _httpClient.PostAsJsonAsync("api/products", request);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
