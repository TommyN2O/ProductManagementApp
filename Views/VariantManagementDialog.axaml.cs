using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using ProductManagementApp.Models;
using ProductManagementApp.ViewModels;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;

namespace ProductManagementApp.Views;

public partial class VariantManagementDialog : Window
{
    public VariantManagementDialog()
    {
        InitializeComponent();
    }

    public VariantManagementDialog(ObservableCollection<ProductVariant> variants)
    {
        InitializeComponent();
        DataContext = new VariantManagementDialogViewModel(variants);
        
        // Subscribe to property changes for validation border updates
        if (DataContext is VariantManagementDialogViewModel viewModel)
        {
            viewModel.PropertyChanged += OnViewModelPropertyChanged;
        }
    }

    public static async Task<bool> ShowAsync(ObservableCollection<ProductVariant> variants, Window owner)
    {
        var dialog = new VariantManagementDialog(variants);
        dialog.Owner = owner;
        
        var result = await dialog.ShowDialog<bool?>(owner);
        return result ?? false;
    }

    private async void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is VariantManagementDialogViewModel viewModel)
        {
            bool canClose = await viewModel.Cancel();
            if (canClose)
            {
                Close(false);
            }
        }
        else
        {
            Close(false);
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(VariantManagementDialogViewModel.VariantNameError))
        {
            UpdateVariantNameFieldBorder();
        }
    }

    private void UpdateVariantNameFieldBorder()
    {
        if (DataContext is VariantManagementDialogViewModel viewModel)
        {
            var textBox = this.FindControl<TextBox>("VariantNameTextBox");
            if (textBox != null)
            {
                if (!string.IsNullOrEmpty(viewModel.VariantNameError))
                {
                    textBox.BorderBrush = new SolidColorBrush(Color.Parse("#E74C3C"));
                }
                else
                {
                    textBox.BorderBrush = new SolidColorBrush(Color.Parse("#BDC3C7"));
                }
            }
        }
    }

    private void DoneButton_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is VariantManagementDialogViewModel viewModel)
        {
            viewModel.ApplyChanges();
        }
        Close(true);
    }
}