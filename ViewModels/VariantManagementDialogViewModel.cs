using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProductManagementApp.Models;
using ProductManagementApp.Views;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace ProductManagementApp.ViewModels;

public partial class VariantManagementDialogViewModel : DialogViewModelBase
{
    private readonly ObservableCollection<ProductVariant> _originalVariants;

    [ObservableProperty]
    private ObservableCollection<ProductVariant> _variants;

    [ObservableProperty]
    private ObservableCollection<VariantOption> _allVariantOptions;

    [ObservableProperty]
    private ProductVariant? _selectedVariant;

    [ObservableProperty]
    private string _variantName = string.Empty;

    [ObservableProperty]
    private string _variantDescription = string.Empty;

    [ObservableProperty]
    private string _optionValue = string.Empty;

    [ObservableProperty]
    private string _variantNameError = string.Empty;

    [ObservableProperty]
    private bool _isEditingVariant = false;

    [ObservableProperty]
    private bool _isEditingOption = false;

    [ObservableProperty]
    private bool _variantDetailsVisible = false;

    [ObservableProperty]
    private bool _optionDetailsVisible = false;

    [ObservableProperty]
    private bool _hasModifications = false;

    private ProductVariant? _currentVariant;
    private VariantOption? _currentOption;

    public VariantManagementDialogViewModel(ObservableCollection<ProductVariant> variants)
    {
        _originalVariants = variants;
        
        // Create a working copy of variants
        Variants = new ObservableCollection<ProductVariant>();
        foreach (var variant in variants)
        {
            var variantCopy = new ProductVariant
            {
                Id = variant.Id,
                Name = variant.Name,
                Description = variant.Description,
                Options = new ObservableCollection<VariantOption>()
            };
            
            foreach (var option in variant.Options)
            {
                variantCopy.Options.Add(new VariantOption
                {
                    Id = option.Id,
                    Value = option.Value,
                    DisplayName = option.DisplayName,
                    ProductVariantId = option.ProductVariantId
                });
            }
            
            Variants.Add(variantCopy);
        }
        
        AllVariantOptions = new ObservableCollection<VariantOption>();
        foreach (var variant in Variants)
        {
            foreach (var option in variant.Options)
            {
                AllVariantOptions.Add(option);
            }
        }
    }

    partial void OnSelectedVariantChanged(ProductVariant? value)
    {
        UpdateUIState();
    }

    [RelayCommand]
    private void AddVariant()
    {
        _currentVariant = null;
        IsEditingVariant = true;
        VariantName = string.Empty;
        VariantDescription = string.Empty;
        VariantDetailsVisible = true;
        VariantNameError = string.Empty;
        UpdateUIState();
    }

    [RelayCommand]
    private void SaveVariant()
    {
        var nameValidationError = ValidateRequired(VariantName, "Name");
        if (nameValidationError != null)
        {
            VariantNameError = nameValidationError;
            return;
        }

        VariantNameError = string.Empty;

        string capitalizedName = CapitalizeFirstLetter(VariantName.Trim());
        string capitalizedDescription = CapitalizeFirstLetter(VariantDescription?.Trim() ?? "");

        if (_currentVariant == null)
        {
            var newVariant = new ProductVariant
            {
                Id = Variants.Count > 0 ? Variants.Max(v => v.Id) + 1 : 1,
                Name = capitalizedName,
                Description = capitalizedDescription
            };
            Variants.Add(newVariant);
            HasModifications = true;
        }
        else
        {
            _currentVariant.Name = capitalizedName;
            _currentVariant.Description = capitalizedDescription;
            HasModifications = true;
        }

        IsEditingVariant = false;
        _currentVariant = null;
        VariantName = string.Empty;
        VariantDescription = string.Empty;
        VariantDetailsVisible = false;
        UpdateUIState();
    }

    [RelayCommand]
    private async Task CancelVariant()
    {
        bool hasChanges = IsEditingVariant && (
            !string.IsNullOrWhiteSpace(VariantName) || 
            !string.IsNullOrWhiteSpace(VariantDescription));

        if (hasChanges)
        {
            bool confirmed = await ShowConfirmationDialog(
                "You have unsaved changes. Are you sure you want to cancel? Your modifications will not be saved.");

            if (!confirmed)
            {
                return;
            }
        }

        IsEditingVariant = false;
        _currentVariant = null;
        VariantName = string.Empty;
        VariantDescription = string.Empty;
        VariantDetailsVisible = false;
        VariantNameError = string.Empty;
        UpdateUIState();
    }

    [RelayCommand]
    private void EditVariant(ProductVariant variant)
    {
        _currentVariant = variant;
        IsEditingVariant = true;
        VariantName = variant.Name;
        VariantDescription = variant.Description;
        VariantDetailsVisible = true;
        VariantNameError = string.Empty;
        UpdateUIState();
    }

    [RelayCommand]
    private async Task DeleteVariant(ProductVariant variant)
    {
        bool confirmed = await ShowConfirmationDialog(
            $"Are you sure you want to delete the variant '{variant.Name}'? This will also delete all its options.");

        if (confirmed)
        {
            var optionsToRemove = AllVariantOptions.Where(o => o.ProductVariantId == variant.Id).ToList();
            foreach (var option in optionsToRemove)
            {
                AllVariantOptions.Remove(option);
            }
            
            Variants.Remove(variant);
            HasModifications = true;
            
            if (SelectedVariant == variant)
            {
                SelectedVariant = null;
            }
        }
    }

    [RelayCommand]
    private void AddOption()
    {
        if (SelectedVariant == null) return;

        _currentOption = null;
        IsEditingOption = true;
        OptionValue = string.Empty;
        OptionDetailsVisible = true;
        UpdateUIState();
    }

    [RelayCommand]
    private void SaveOption()
    {
        if (SelectedVariant == null || string.IsNullOrWhiteSpace(OptionValue))
            return;

        string capitalizedValue = CapitalizeFirstLetter(OptionValue.Trim());

        if (_currentOption == null)
        {
            var newOption = new VariantOption
            {
                Id = AllVariantOptions.Count > 0 ? AllVariantOptions.Max(o => o.Id) + 1 : 1,
                DisplayName = capitalizedValue,
                Value = capitalizedValue,
                ProductVariantId = SelectedVariant.Id
            };
            SelectedVariant.Options.Add(newOption);
            AllVariantOptions.Add(newOption);
            HasModifications = true;
        }
        else
        {
            _currentOption.DisplayName = capitalizedValue;
            _currentOption.Value = capitalizedValue;
            HasModifications = true;
        }

        IsEditingOption = false;
        _currentOption = null;
        OptionValue = string.Empty;
        OptionDetailsVisible = false;
        UpdateUIState();
    }

    [RelayCommand]
    private async Task CancelOption()
    {
        bool hasChanges = IsEditingOption && !string.IsNullOrWhiteSpace(OptionValue);

        if (hasChanges)
        {
            bool confirmed = await ShowConfirmationDialog(
                "You have unsaved changes. Are you sure you want to cancel? Your modifications will not be saved.");

            if (!confirmed)
            {
                return;
            }
        }

        IsEditingOption = false;
        _currentOption = null;
        OptionValue = string.Empty;
        OptionDetailsVisible = false;
        UpdateUIState();
    }

    [RelayCommand]
    private void EditOption(VariantOption option)
    {
        _currentOption = option;
        IsEditingOption = true;
        OptionValue = option.Value;
        OptionDetailsVisible = true;
        UpdateUIState();
    }

    [RelayCommand]
    private async Task DeleteOption(VariantOption option)
    {
        bool confirmed = await ShowConfirmationDialog(
            $"Are you sure you want to delete the option '{option.Value}'?");

        if (confirmed && SelectedVariant != null)
        {
            SelectedVariant.Options.Remove(option);
            AllVariantOptions.Remove(option);
            HasModifications = true;
        }
    }

    public void ApplyChanges()
    {
        // Clear the original collection
        _originalVariants.Clear();
        
        // Copy all variants from the working copy to the original
        foreach (var variant in Variants)
        {
            var originalVariant = new ProductVariant
            {
                Id = variant.Id,
                Name = variant.Name,
                Description = variant.Description,
                Options = new ObservableCollection<VariantOption>()
            };
            
            foreach (var option in variant.Options)
            {
                originalVariant.Options.Add(new VariantOption
                {
                    Id = option.Id,
                    Value = option.Value,
                    DisplayName = option.DisplayName,
                    ProductVariantId = option.ProductVariantId
                });
            }
            
            _originalVariants.Add(originalVariant);
        }
    }

    [RelayCommand]
    public async Task<bool> Cancel()
    {
        bool hasUnsavedChanges = IsEditingVariant || IsEditingOption || HasModifications;

        if (hasUnsavedChanges)
        {
            string message = IsEditingVariant || IsEditingOption
                ? "You have unsaved changes in the form. Are you sure you want to close? Your modifications will not be saved."
                : "You have made changes to variants/options. Are you sure you want to cancel? Your modifications will not be saved.";

            bool confirmed = await ShowConfirmationDialog(message);

            if (!confirmed)
            {
                return false;
            }
        }

        return true;
    }

    private void UpdateUIState()
    {
        OnPropertyChanged(nameof(CanAddOption));
        OnPropertyChanged(nameof(CanSaveVariant));
        OnPropertyChanged(nameof(CanCancelVariant));
        OnPropertyChanged(nameof(CanSaveOption));
        OnPropertyChanged(nameof(CanCancelOption));
    }

    public bool CanAddOption => !IsEditingOption && SelectedVariant != null;
    public bool CanSaveVariant => IsEditingVariant;
    public bool CanCancelVariant => IsEditingVariant;
    public bool CanSaveOption => IsEditingOption;
    public bool CanCancelOption => IsEditingOption;
}
