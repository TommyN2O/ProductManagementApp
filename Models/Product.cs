using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ProductManagementApp.Models;

public class Product : INotifyPropertyChanged
{
    private int _id;
    private string _name = string.Empty;
    private decimal _price;
    private string _description = string.Empty;
    private string _category = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public Product()
    {
        AssignedVariantOptions.CollectionChanged += (s, e) => OnPropertyChanged(nameof(HasAssignedOptions));
    }

    public int Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public decimal Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public string Category
    {
        get => _category;
        set => SetProperty(ref _category, value);
    }

    public ObservableCollection<ProductVariant> Variants { get; set; } = new();
    public ObservableCollection<VariantOption> AssignedVariantOptions { get; set; } = new();

    public bool HasAssignedOptions => AssignedVariantOptions.Count > 0;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}

public class ProductVariant
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ObservableCollection<VariantOption> Options { get; set; } = new();
}

public class VariantOption
{
    public int Id { get; set; }
    public string Value { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int ProductVariantId { get; set; }
}