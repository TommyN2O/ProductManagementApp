using Avalonia.Controls;
using Avalonia.Interactivity;
using ProductManagementApp.Models;
using ProductManagementApp.ViewModels;
using System.Threading.Tasks;

namespace ProductManagementApp.Views;

public partial class VariantOptionAssignmentDialog : Window
{
    public VariantOptionAssignmentDialog()
    {
        InitializeComponent();
    }

    public VariantOptionAssignmentDialog(Product product) : this()
    {
        DataContext = new VariantOptionAssignmentDialogViewModel(product);
    }

    public static async Task<bool> ShowAsync(Product product, Window owner)
    {
        var dialog = new VariantOptionAssignmentDialog(product);
        dialog.Owner = owner;
        
        var result = await dialog.ShowDialog<bool?>(owner);
        return result ?? false;
    }

    private void ApplyButton_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is VariantOptionAssignmentDialogViewModel viewModel)
        {
            viewModel.Apply();
        }
        Close(true);
    }

    private async void CancelButton_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is VariantOptionAssignmentDialogViewModel viewModel)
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
}
