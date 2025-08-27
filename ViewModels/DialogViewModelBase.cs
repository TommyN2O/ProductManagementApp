using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using ProductManagementApp.Views;
using System.Threading.Tasks;

namespace ProductManagementApp.ViewModels;

public abstract class DialogViewModelBase : ViewModelBase
{
    protected async Task<bool> ShowConfirmationDialog(string message)
    {
        var mainWindow = GetMainWindow();
        if (mainWindow != null)
        {
            return await ConfirmationDialog.ShowAsync(message, mainWindow);
        }
        return true;
    }

    protected Window? GetMainWindow()
    {
        if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            return desktop.MainWindow;
        }
        return null;
    }

    protected string CapitalizeFirstLetter(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input ?? string.Empty;

        input = input.Trim();
        if (input.Length == 0)
            return input;

        return char.ToUpper(input[0]) + (input.Length > 1 ? input.Substring(1).ToLower() : "");
    }

    protected string? ValidateRequired(string? value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return $"{fieldName} is required";
        }
        return null;
    }

    protected string? ValidateLength(string? value, string fieldName, int minLength = 1, int maxLength = 100)
    {
        if (string.IsNullOrEmpty(value))
            return null;

        if (value.Length < minLength)
        {
            return $"{fieldName} must be at least {minLength} character{(minLength == 1 ? "" : "s")} long";
        }

        if (value.Length > maxLength)
        {
            return $"{fieldName} cannot exceed {maxLength} characters";
        }

        return null;
    }
}
