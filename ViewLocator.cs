using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace ProductManagementApp;

public class ViewLocator : IDataTemplate
{
    public Control? Build(object? param)
    {
        if (param is null)
            return null;
        
        try
        {
            // Get the ViewModel type name and create the corresponding View type name
            var viewModelName = param.GetType().Name;
            var viewName = viewModelName.Replace("ViewModel", "");
            
            Console.WriteLine($"ViewLocator: Looking for view '{viewName}' for ViewModel '{viewModelName}'");
            
            // Search through all loaded assemblies to find the View type
            var viewType = AppDomain.CurrentDomain.GetAssemblies()
                .SelectMany(assembly => assembly.GetTypes())
                .FirstOrDefault(type => type.Name == viewName && type.Namespace == "ProductManagementApp.Views");

            if (viewType != null)
            {
                Console.WriteLine($"ViewLocator: Found view type '{viewType.FullName}'");
                var control = (Control)Activator.CreateInstance(viewType)!;
                Console.WriteLine($"ViewLocator: Successfully created control of type '{control.GetType().Name}'");
                return control;
            }
            
            Console.WriteLine($"ViewLocator: View not found for '{viewName}'");
            return new TextBlock { Text = $"View not found: {viewName}" };
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ViewLocator: Error creating view: {ex.Message}");
            Console.WriteLine($"ViewLocator: Stack trace: {ex.StackTrace}");
            return new TextBlock { Text = $"Error: {ex.Message}" };
        }
    }

    public bool Match(object? data)
    {
        var result = data != null && data.GetType().Name.EndsWith("ViewModel");
        Console.WriteLine($"ViewLocator.Match: {data?.GetType().Name} -> {result}");
        return result;
    }
}