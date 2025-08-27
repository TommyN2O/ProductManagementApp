using ProductManagementApp.Models;
using ProductManagementApp.Views;
using System.Collections.ObjectModel;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;

namespace ProductManagementApp.ViewModels;

public class ProductDetailPageViewModel : ViewModelBase
{
    private readonly MainWindowViewModel _mainWindow;
    private readonly ProductListPageViewModel _productListPage;
    private readonly Product? _originalProduct;
    private readonly bool _isNewProduct;
    private Product? _product;
    private string? _nameError;
    private string? _priceError;
    private string _priceText = string.Empty;
    private bool _isValid = true;
    private bool _validationAttempted = false;
    private bool _hasUnsavedChanges = false;
    

    private readonly string _originalName;
    private readonly decimal _originalPrice;
    private readonly string _originalDescription;
    private readonly string _originalCategory;
    private readonly int _originalVariantCount;
    private readonly int _originalAssignedVariantOptionsCount;

    public Product? Product
    {
        get => _product;
        set 
        { 
            if (_product != null)
            {
                _product.PropertyChanged -= OnProductPropertyChanged;
            }
            
            SetProperty(ref _product, value);
            
            if (_product != null)
            {
                _product.PropertyChanged += OnProductPropertyChanged;
            }
            
            if (_validationAttempted)
                ValidateForm();
        }
    }

    public string? NameError
    {
        get => _nameError;
        set => SetProperty(ref _nameError, value);
    }

    public string? PriceError
    {
        get => _priceError;
        set => SetProperty(ref _priceError, value);
    }

    public string PriceText
    {
        get => _priceText;
        set 
        { 
            SetProperty(ref _priceText, value);
            HasUnsavedChanges = true;
            if (_validationAttempted)
                ValidateForm();
        }
    }

    public bool IsValid
    {
        get => _isValid;
        set => SetProperty(ref _isValid, value);
    }

    public bool HasUnsavedChanges
    {
        get => _hasUnsavedChanges;
        set => SetProperty(ref _hasUnsavedChanges, value);
    }

    private bool HasActualChanges()
    {
        if (Product == null) return false;
        
        return Product.Name != _originalName ||
               Product.Price != _originalPrice ||
               Product.Description != _originalDescription ||
               Product.Category != _originalCategory ||
               Product.Variants.Count != _originalVariantCount ||
               Product.AssignedVariantOptions.Count != _originalAssignedVariantOptionsCount;
    }

    private bool HasAnyChanges()
    {
        if (Product == null) return false;
        
        return !string.IsNullOrWhiteSpace(Product.Name) ||
               Product.Price > 0 ||
               !string.IsNullOrWhiteSpace(Product.Description) ||
               !string.IsNullOrWhiteSpace(Product.Category) ||
               Product.Variants.Count > 0 ||
               Product.AssignedVariantOptions.Count > 0;
    }

    public ProductDetailPageViewModel(MainWindowViewModel mainWindow, ProductListPageViewModel productListPage, Product? product)
    {
        _mainWindow = mainWindow;
        _productListPage = productListPage;
        _originalProduct = product;
        _isNewProduct = product == null;
        
        if (product == null)
        {
            _originalName = string.Empty;
            _originalPrice = 0m;
            _originalDescription = string.Empty;
            _originalCategory = string.Empty;
            _originalVariantCount = 0;
            _originalAssignedVariantOptionsCount = 0;
            
            Product = new Product
            {
                Id = 0,
                Name = string.Empty,
                Price = 0m,
                Description = string.Empty,
                Category = string.Empty,
                Variants = new ObservableCollection<ProductVariant>(),
                AssignedVariantOptions = new ObservableCollection<VariantOption>()
            };
        }
        else
        {
            _originalName = product.Name ?? string.Empty;
            _originalPrice = product.Price;
            _originalDescription = product.Description ?? string.Empty;
            _originalCategory = product.Category ?? string.Empty;
            _originalVariantCount = product.Variants.Count;
            _originalAssignedVariantOptionsCount = product.AssignedVariantOptions.Count;
            
            Product = new Product
            {
                Id = product.Id,
                Name = product.Name ?? string.Empty,
                Price = product.Price,
                Description = product.Description ?? string.Empty,
                Category = product.Category ?? string.Empty,
                Variants = new ObservableCollection<ProductVariant>(product.Variants ?? new ObservableCollection<ProductVariant>()),
                AssignedVariantOptions = new ObservableCollection<VariantOption>(product.AssignedVariantOptions ?? new ObservableCollection<VariantOption>())
            };
            
            _priceText = product.Price.ToString();
        }
    }

    private void OnProductPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        HasUnsavedChanges = true;
        
        if (e.PropertyName == nameof(Product.Name) && _validationAttempted)
        {
            ValidateForm();
        }
    }

    private string CapitalizeFirstLetter(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        input = input.Trim();
        if (input.Length == 0)
            return input;

        return char.ToUpper(input[0]) + (input.Length > 1 ? input.Substring(1).ToLower() : "");
    }

    public void Save()
    {
        _validationAttempted = true;
        
        if (Product != null)
        {
            Product.Name = CapitalizeFirstLetter(Product.Name);
            Product.Description = CapitalizeFirstLetter(Product.Description);
            Product.Category = CapitalizeFirstLetter(Product.Category);
        }
        
        if (ValidateForm())
        {
            if (Product != null)
            {
                if (_isNewProduct)
                {
                    Product.Id = _productListPage.Products.Count > 0 ? _productListPage.Products.Max(p => p.Id) + 1 : 1;
                    _productListPage.Products.Add(Product);
                    _productListPage.FilterProducts();
                    Console.WriteLine($"New product '{Product.Name}' has been added.");
                }
                else if (_originalProduct != null)
                {
                    _originalProduct.Name = Product.Name;
                    _originalProduct.Price = Product.Price;
                    _originalProduct.Description = Product.Description;
                    _originalProduct.Category = Product.Category;
                    
                    _originalProduct.Variants.Clear();
                    foreach (var variant in Product.Variants)
                    {
                        _originalProduct.Variants.Add(variant);
                    }
                    
                    _originalProduct.AssignedVariantOptions.Clear();
                    foreach (var option in Product.AssignedVariantOptions)
                    {
                        _originalProduct.AssignedVariantOptions.Add(option);
                    }
                    
                    Console.WriteLine($"Product '{Product.Name}' has been updated.");
                }
                
                HasUnsavedChanges = false;
                _mainWindow.CurrentPage = _productListPage;
            }
        }
    }

    public async Task Cancel()
    {
        bool shouldShowDialog = _isNewProduct ? HasAnyChanges() : HasActualChanges();
        
        if (shouldShowDialog)
        {
            var mainWindow = GetMainWindow();
            bool confirmed = await ConfirmationDialog.ShowAsync(
                "You have unsaved changes. Are you sure you want to cancel without saving?", 
                mainWindow);

            if (!confirmed)
            {
                return;
            }
        }
        
        _mainWindow.CurrentPage = _productListPage;
    }

    private Window GetMainWindow()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            return desktop.MainWindow ?? throw new InvalidOperationException("Main window not found");
        }
        throw new InvalidOperationException("Application lifetime not supported");
    }

    private bool ValidateForm()
    {
        bool isValid = true;

        if (_validationAttempted)
        {
            if (string.IsNullOrWhiteSpace(Product?.Name))
            {
                NameError = "Product name is required and cannot be empty";
                isValid = false;
            }
            else if (Product.Name.Length < 2)
            {
                NameError = "Product name must be at least 2 characters long";
                isValid = false;
            }
            else if (Product.Name.Length > 100)
            {
                NameError = "Product name cannot exceed 100 characters";
                isValid = false;
            }
            else
            {
                NameError = null;
            }

            if (string.IsNullOrWhiteSpace(PriceText))
            {
                PriceError = "Price is required";
                isValid = false;
            }
            else if (!decimal.TryParse(PriceText, out decimal price))
            {
                PriceError = "Price must be a valid number";
                isValid = false;
            }
            else if (price <= 0)
            {
                PriceError = "Price must be greater than 0";
                isValid = false;
            }
            else if (price > 999999.99m)
            {
                PriceError = "Price cannot exceed 999,999.99";
                isValid = false;
            }
            else if (PriceText.Contains('.') && PriceText.Split('.')[1].Length > 2)
            {
                PriceError = "Price can have maximum 2 decimal places";
                isValid = false;
            }
            else
            {
                PriceError = null;
                if (Product != null)
                {
                    Product.Price = price;
                }
            }
        }
        else
        {
            isValid = true;
            NameError = null;
            PriceError = null;
        }

        IsValid = isValid;
        return isValid;
    }
}