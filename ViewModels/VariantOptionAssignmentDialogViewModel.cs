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

public partial class VariantOptionAssignmentDialogViewModel : DialogViewModelBase
{
    private readonly Product _product;
    private readonly ObservableCollection<VariantOption> _originalSelectedOptions;

    [ObservableProperty]
    private ObservableCollection<VariantOption> _selectedOptions;

    [ObservableProperty]
    private ObservableCollection<VariantDisplayModel> _variantDisplayModels;

    [ObservableProperty]
    private bool _hasModifications = false;

    public VariantOptionAssignmentDialogViewModel(Product product)
    {
        _product = product;
        _selectedOptions = new ObservableCollection<VariantOption>();
        _originalSelectedOptions = new ObservableCollection<VariantOption>();
        _variantDisplayModels = new ObservableCollection<VariantDisplayModel>();
        
        InitializeSelections();
        BuildVariantDisplayModels();
    }

    private void InitializeSelections()
    {
        foreach (var option in _product.AssignedVariantOptions)
        {
            SelectedOptions.Add(option);
            _originalSelectedOptions.Add(option);
        }
    }

    private void BuildVariantDisplayModels()
    {
        VariantDisplayModels.Clear();

        foreach (var variant in _product.Variants)
        {
            if (variant.Options.Count == 0) continue;

            var variantModel = new VariantDisplayModel
            {
                Variant = variant,
                OptionModels = new ObservableCollection<OptionDisplayModel>()
            };

            foreach (var option in variant.Options)
            {
                var optionModel = new OptionDisplayModel
                {
                    Option = option,
                    IsSelected = SelectedOptions.Any(so => so.Id == option.Id),
                    ToggleSelectionCommand = new RelayCommand<OptionDisplayModel>(ToggleOptionSelection)
                };

                variantModel.OptionModels.Add(optionModel);
            }

            VariantDisplayModels.Add(variantModel);
        }
    }

    [RelayCommand]
    private void ToggleOptionSelection(OptionDisplayModel? optionModel)
    {
        if (optionModel?.Option == null) return;

        if (optionModel.IsSelected)
        {
            if (!SelectedOptions.Any(so => so.Id == optionModel.Option.Id))
            {
                SelectedOptions.Add(optionModel.Option);
            }
        }
        else
        {
            var existingOption = SelectedOptions.FirstOrDefault(so => so.Id == optionModel.Option.Id);
            if (existingOption != null)
            {
                SelectedOptions.Remove(existingOption);
            }
        }

        UpdateModificationsFlag();
    }

    [RelayCommand]
    public void Apply()
    {
        _product.AssignedVariantOptions.Clear();
        foreach (var option in SelectedOptions)
        {
            _product.AssignedVariantOptions.Add(option);
        }
    }

    [RelayCommand]
    public async Task<bool> Cancel()
    {
        if (HasChanges())
        {
            bool confirmed = await ShowConfirmationDialog(
                "You have made changes to the variant option selection. Are you sure you want to cancel? Your modifications will not be saved.");

            if (!confirmed)
            {
                return false;
            }
        }

        return true;
    }

    private void UpdateModificationsFlag()
    {
        HasModifications = HasChanges();
    }

    private bool HasChanges()
    {
        if (SelectedOptions.Count != _originalSelectedOptions.Count)
            return true;

        foreach (var originalOption in _originalSelectedOptions)
        {
            if (!SelectedOptions.Any(so => so.Id == originalOption.Id))
                return true;
        }

        foreach (var selectedOption in SelectedOptions)
        {
            if (!_originalSelectedOptions.Any(oo => oo.Id == selectedOption.Id))
                return true;
        }

        return false;
    }

    public bool HasVariantOptions => VariantDisplayModels.Count > 0;
}


public partial class VariantDisplayModel : ObservableObject
{
    [ObservableProperty]
    private ProductVariant _variant = new();

    [ObservableProperty]
    private ObservableCollection<OptionDisplayModel> _optionModels = new();
}

public partial class OptionDisplayModel : ObservableObject
{
    [ObservableProperty]
    private VariantOption _option = new();

    [ObservableProperty]
    private bool _isSelected;

    public RelayCommand<OptionDisplayModel>? ToggleSelectionCommand { get; set; }
}