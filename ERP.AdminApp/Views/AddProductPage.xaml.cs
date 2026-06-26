using ERP.AdminApp.Models;
using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class AddProductPage : ContentPage
{
    private readonly ProductService _productService;

    public AddProductPage(ProductService productService)
    {
        InitializeComponent();
        _productService = productService;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        string sku = SkuEntry.Text?.Trim() ?? string.Empty;
        string name = NameEntry.Text?.Trim() ?? string.Empty;
        string category = CategoryEntry.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(sku) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(category))
        {
            ErrorLabel.Text = "من فضلك أكمل كل الحقول المطلوبة";
            ErrorLabel.IsVisible = true;
            return;
        }

        if (!decimal.TryParse(SafeStockEntry.Text, out decimal safeStock) ||
            !decimal.TryParse(BasePriceEntry.Text, out decimal basePrice) ||
            !decimal.TryParse(PurchasePriceEntry.Text, out decimal purchasePrice))
        {
            ErrorLabel.Text = "من فضلك أدخل أرقام صحيحة في الحقول الرقمية";
            ErrorLabel.IsVisible = true;
            return;
        }

        LoadingIndicator.IsVisible = true;
        LoadingIndicator.IsRunning = true;

        var request = new CreateProductRequest(sku, name, 0, safeStock, basePrice, purchasePrice);
        bool success = await _productService.AddProductAsync(request, category);

        LoadingIndicator.IsVisible = false;
        LoadingIndicator.IsRunning = false;

        if (success)
        {
            await DisplayAlert("تم", "تم إضافة المنتج بنجاح", "حسناً");
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            ErrorLabel.Text = "حدث خطأ أثناء إضافة المنتج";
            ErrorLabel.IsVisible = true;
        }
    }
}