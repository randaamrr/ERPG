using ERP.AdminApp.Services;

namespace ERP.AdminApp.Views;

public partial class ProductsPage : ContentPage
{
    private readonly ProductService _productService;

    public ProductsPage(ProductService productService)
    {
        InitializeComponent();
        _productService = productService;
    }

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);
        await LoadProductsAsync();
    }

    private async Task LoadProductsAsync()
    {
        LoadingLabel.IsVisible = true;

        var products = await _productService.GetAllProductsAsync();

        ProductsCollectionView.ItemsSource = products;
        LoadingLabel.IsVisible = false;
    }

    private async void OnAddProductClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AddProductPage));
    }
}