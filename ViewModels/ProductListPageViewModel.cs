using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using ProductManagementApp.Models;
using System;
using System.Threading.Tasks;
using ProductManagementApp.Views;
using Avalonia.Controls;
using System.Linq;

namespace ProductManagementApp.ViewModels;

public partial class ProductListPageViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _mainWindow;

    [ObservableProperty]
    private ObservableCollection<Product> _products = new();

    [ObservableProperty]
    private ObservableCollection<Product> _filteredProducts = new();

    [ObservableProperty]
    private Product? _selectedProduct;

    public bool IsProductSelected => SelectedProduct != null;

    partial void OnSelectedProductChanged(Product? value)
    {
        OnPropertyChanged(nameof(IsProductSelected));
    }

    [ObservableProperty]
    private string _searchText = string.Empty;

    partial void OnSearchTextChanged(string value)
    {
        FilterProducts();
    }

    public void FilterProducts()
    {
        FilteredProducts.Clear();
        
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            // Show all products when search is empty
            foreach (var product in Products)
            {
                FilteredProducts.Add(product);
            }
        }
        else
        {
            // Filter products based on search text
            var filteredList = Products.Where(p => 
                p.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                p.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                p.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                p.Price.ToString().Contains(SearchText)
            ).ToList();

            foreach (var product in filteredList)
            {
                FilteredProducts.Add(product);
            }
        }
    }

    [RelayCommand]
    private void ClearSearch()
    {
        SearchText = string.Empty;
    }

    [RelayCommand]
    private void AddProduct()
    {
        // Create a new empty product and navigate to detail page
        var detailPage = new ProductDetailPageViewModel(_mainWindow, this, null);
        _mainWindow.CurrentPage = detailPage;
    }

    [RelayCommand]
    private void EditProduct(Product? product = null)
    {
        var productToEdit = product ?? SelectedProduct;
        if (productToEdit != null)
        {
            // Load selected product data into the form
            var detailPage = new ProductDetailPageViewModel(_mainWindow, this, productToEdit);
            _mainWindow.CurrentPage = detailPage;
        }
    }

    [RelayCommand]
    private async Task DeleteProduct(Product? product = null)
    {
        var productToDelete = product ?? SelectedProduct;
        if (productToDelete != null)
        {
            // Get the main window to use as dialog owner
            var mainWindow = GetMainWindow();
            
            // Show confirmation dialog
            bool confirmed = await ConfirmationDialog.ShowAsync(
                $"Are you sure you want to delete '{productToDelete.Name}'?", mainWindow);

            if (confirmed)
            {
                Products.Remove(productToDelete);
                FilterProducts(); // Refresh filtered list
                SelectedProduct = null; // Clear selection
                Console.WriteLine($"Product '{productToDelete.Name}' has been deleted.");
            }
        }
    }

    [RelayCommand]
    private void BackToMain()
    {
        // Navigate back to main menu
        _mainWindow.CurrentPage = null;
    }

    private Window GetMainWindow()
    {
        // Find the main window from the application
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            return desktop.MainWindow ?? throw new InvalidOperationException("Main window not found");
        }
        throw new InvalidOperationException("Application lifetime not supported");
    }

    public ProductListPageViewModel(MainWindowViewModel mainWindow)
    {
        _mainWindow = mainWindow;

        // Sample data with more detailed information
        Products.Add(new Product { Id = 1, Name = "Laptop Computer", Price = 999.99m, Description = "High-performance laptop for business use", Category = "Electronics" });
        Products.Add(new Product { Id = 2, Name = "Wireless Mouse", Price = 29.99m, Description = "Ergonomic wireless mouse with USB receiver", Category = "Electronics" });
        Products.Add(new Product { Id = 3, Name = "USB-C Cable", Price = 19.99m, Description = "3-meter USB-C charging and data cable", Category = "Accessories" });
        Products.Add(new Product { Id = 4, Name = "Office Chair", Price = 199.99m, Description = "Comfortable ergonomic office chair", Category = "Furniture" });
        Products.Add(new Product { Id = 5, Name = "Smartphone", Price = 699.99m, Description = "Latest model smartphone with advanced features", Category = "Electronics" });
        
        // Initialize filtered products with all products
        FilterProducts();
        
        Console.WriteLine($"Added {Products.Count} products to the collection");
    }
}