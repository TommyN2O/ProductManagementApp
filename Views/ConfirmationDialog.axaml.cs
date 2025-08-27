using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Threading.Tasks;

namespace ProductManagementApp.Views;

public partial class ConfirmationDialog : Window
{
    public bool Result { get; private set; }
    
    public ConfirmationDialog()
    {
        InitializeComponent();
        
        // Wire up button events
        YesButton.Click += OnYesClicked;
        NoButton.Click += OnNoClicked;
    }
    
    public void SetMessage(string message)
    {
        MessageText.Text = message;
    }
    
    private void OnYesClicked(object? sender, RoutedEventArgs e)
    {
        Result = true;
        Close();
    }
    
    private void OnNoClicked(object? sender, RoutedEventArgs e)
    {
        Result = false;
        Close();
    }
    
    public static async Task<bool> ShowAsync(string message, Window owner)
    {
        var dialog = new ConfirmationDialog();
        dialog.SetMessage(message);
        
        await dialog.ShowDialog(owner);
        return dialog.Result;
    }
}
