using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using ProductManagementApp.ViewModels;
using ProductManagementApp.Models;
using System.Linq;

namespace ProductManagementApp.Views;

public partial class ProductDetailPage : UserControl
{
    public ProductDetailPage()
    {
        InitializeComponent();
        
        // Add event handler to prevent comma input in price field
        PriceTextBox.KeyDown += PriceTextBox_KeyDown;
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ProductDetailPageViewModel viewModel)
        {
            viewModel.Save();
        }
    }

    private async void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ProductDetailPageViewModel viewModel)
        {
            await viewModel.Cancel();
        }
    }

    private async void ManageVariantsButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ProductDetailPageViewModel viewModel && viewModel.Product != null)
        {
            var mainWindow = GetMainWindow();
            if (mainWindow != null)
            {
                bool result = await VariantManagementDialog.ShowAsync(viewModel.Product.Variants, mainWindow);
                if (result)
                {
                    // The dialog has already updated the variants collection
                    // Force UI refresh by triggering property change notification
                    // We'll refresh the UI by updating a dummy property
                }
            }
        }
    }

    private async void AssignVariantOptionsButton_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is ProductDetailPageViewModel viewModel && viewModel.Product != null)
        {
            var mainWindow = GetMainWindow();
            if (mainWindow != null)
            {
                var assignDialog = new VariantOptionAssignmentDialog(viewModel.Product);
                bool result = await assignDialog.ShowDialog<bool>(mainWindow);
                if (result)
                {
                    // Force UI refresh by invalidating the visual
                    InvalidateVisual();
                }
            }
        }
    }

    private void RemoveAssignedOptionButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is VariantOption option &&
            DataContext is ProductDetailPageViewModel viewModel && viewModel.Product != null)
        {
            viewModel.Product.AssignedVariantOptions.Remove(option);
        }
    }

    private void PriceTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        // Prevent comma input - check if the key would produce a comma
        if (e.Key == Key.OemComma)
        {
            e.Handled = true;
        }
    }

    private Window? GetMainWindow()
    {
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            return desktop.MainWindow;
        }
        return null;
    }
}
