using System.Net.Http.Json;
using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;

    // ⚠️ علم مؤقت: لما زميلك يخلص الـ API الحقيقي، غيّري القيمة دي لـ false
    private const bool UseMockLogin = true;

    public AuthService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri(ApiConfig.BaseUrl),
            Timeout = TimeSpan.FromSeconds(20)
        };
    }

    public async Task<AuthResponse> LoginAsync(string username, string password)
    {
        // 🧪 وضع تجريبي مؤقت - هيشيله زميلك أو انتي لما الـ API الحقيقي يجهز
        if (UseMockLogin)
        {
            await Task.Delay(800); // تأخير بسيط يحاكي وقت اتصال حقيقي

            if (username == "admin" && password == "1234")
            {
                return new AuthResponse
                {
                    Success = true,
                    Token = "mock-token-123",
                    Message = "تم تسجيل الدخول بنجاح (وضع تجريبي)",
                    Role = "Admin"
                };
            }

            return new AuthResponse
            {
                Success = false,
                Message = "اسم المستخدم أو كلمة المرور غير صحيحة (وضع تجريبي)"
            };
        }

        // 🌐 الكود الحقيقي اللي هيشتغل لما الـ API يجهز فعلياً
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
}