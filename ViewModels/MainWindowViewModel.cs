using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProductManagementApp.Models;

namespace ProductManagementApp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private object? _currentPage;
    
    private ProductListPageViewModel? _productListPage;

    [RelayCommand]
    private void NavigateToList()
    {
        if (_productListPage == null)
        {
            _productListPage = new ProductListPageViewModel(this);
        }
        CurrentPage = _productListPage;
    }

    public MainWindowViewModel()
    {
        // Start with the main menu (no page selected)
        CurrentPage = null; // This will show the navigation menu
    }
}