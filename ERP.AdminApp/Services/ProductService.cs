using ERP.AdminApp.Models;

namespace ERP.AdminApp.Services;

public class ProductService
{
    public Task<List<Product>> GetAllProductsAsync()
    {
        return Task.FromResult(new List<Product>());
    }

    public Task<bool> AddProductAsync(CreateProductRequest request, string categoryName)
    {
        return Task.FromResult(false);
    }
}
