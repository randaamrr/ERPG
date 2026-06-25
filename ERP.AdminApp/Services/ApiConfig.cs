namespace ERP.AdminApp.Services;

/// <summary>
/// مكان واحد فقط لعنوان الـ API.
/// لما زميلك يخلص مشروع ERP.API ويشغّله، غيّري القيمة دي بس
/// ومتحتاجيش تروحي تعدلي في أي ملف تاني في المشروع.
/// </summary>
public static class ApiConfig
{
    // ⚠️ Placeholder مؤقت - غيّريه لعنوان الـ API الحقيقي لما يجهز
    // مثال لو شغال محلي على الكمبيوتر: https://localhost:7000
    // مثال لو شغال على Android Emulator: https://10.0.2.2:7000
    public const string BaseUrl = "https://localhost:7000/";
}