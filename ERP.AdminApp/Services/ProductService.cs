using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class ProductService
{
    // ⚠️ علم مؤقت: لما زميلك يخلص الـ API الحقيقي، غيّري القيمة دي لـ false
    private const bool UseMockData = true;

    private static readonly List<Product> _mockProducts = new()
    {
        new Product { Id = 1, SKU = "SKU-001", Name = "زيت عافية 1.5 لتر", CategoryName = "زيوت", CurrentQty = 120, SafeStockQty = 20, BasePrice = 85.50m, PurchasePrice = 70m, IsActive = true },
        new Product { Id = 2, SKU = "SKU-002", Name = "أرز مصري 5 كيلو", CategoryName = "حبوب", CurrentQty = 8, SafeStockQty = 15, BasePrice = 120m, PurchasePrice = 95m, IsActive = true },
        new Product { Id = 3, SKU = "SKU-003", Name = "سكر أبيض 1 كيلو", CategoryName = "سكريات", CurrentQty = 200, SafeStockQty = 30, BasePrice = 28m, PurchasePrice = 22m, IsActive = true },
        new Product { Id = 4, SKU = "SKU-004", Name = "شاي العروسة 250 جرام", CategoryName = "مشروبات", CurrentQty = 45, SafeStockQty = 10, BasePrice = 35m, PurchasePrice = 27m, IsActive = true },
        new Product { Id = 5, SKU = "SKU-005", Name = "معكرونة 400 جرام", CategoryName = "حبوب", CurrentQty = 0, SafeStockQty = 25, BasePrice = 18m, PurchasePrice = 14m, IsActive = false },
    };

    public async Task<bool> AddProductAsync(CreateProductRequest request, string categoryName)
    {
        if (UseMockData)
        {
            await Task.Delay(500);

            int newId = _mockProducts.Max(p => p.Id) + 1;
            _mockProducts.Add(new Product
            {
                Id = newId,
                SKU = request.SKU,
                Name = request.Name,
                CategoryName = categoryName,
                CurrentQty = 0,
                SafeStockQty = request.SafeStockQty,
                BasePrice = request.BasePrice,
                PurchasePrice = request.PurchasePrice,
                IsActive = true
            });

            return true;
        }

        // 🌐 هنا هيتحط الكود الحقيقي لاحقاً (POST /api/products)
        return false;
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        if (UseMockData)
        {
            await Task.Delay(500);
            return _mockProducts;
        }

        // 🌐 هنا هيتحط الكود الحقيقي لاحقاً (GET /api/products)
        return new List<Product>();
    }
}