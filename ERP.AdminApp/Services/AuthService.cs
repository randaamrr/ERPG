using System.Net.Http.Json;
using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;

    public AuthService()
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

    public async Task<AuthResponse> LoginAsync(string username, string password)
    {
        try
        {
            var request = new LoginRequest
            {
                Username = username,
                Password = password
            };

            var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<AuthResponse>();
                return result ?? new AuthResponse { Success = false, Message = "استجابة غير متوقعة من السيرفر" };
            }

            return new AuthResponse
            {
                Success = false,
                Message = "اسم المستخدم أو كلمة المرور غير صحيحة"
            };
        }
        catch (Exception ex)
        {
            return new AuthResponse
            {
                Success = false,
                Message = $"خطأ في الاتصال بالسيرفر: {ex.Message}"
            };
        }
    }

    public async Task<bool> LogoutAsync()
    {
        try
        {
            var token = Preferences.Get("AuthToken", string.Empty);
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            await _httpClient.PostAsync("api/auth/logout", null);

            Preferences.Remove("AuthToken");
            Preferences.Remove("UserRole");
            return true;
        }
        catch
        {
            Preferences.Remove("AuthToken");
            Preferences.Remove("UserRole");
            return true;
        }
    }
}
