using System;
using System.Reflection;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using AvaloniaApp.ViewModels;

namespace AvaloniaApp;

public class ViewLocator : IDataTemplate
{
    public Control? Build(object? param)
    {
        if (param is null)
            return null;

        var name = param.GetType().FullName!.Replace("ViewModel", "View", StringComparison.Ordinal);
        /*
        var type = Type.GetType(name);

        if (type != null)
        {
            return (Control)Activator.CreateInstance(type)!;
        }*/

        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type type = assembly.GetType(name);

            if (type != null)
            {
                return Activator.CreateInstance(type) as Control;
            }
        }

        return new TextBlock { Text = "[ViewLocator] Not Found: " + name };
    }

    public bool Match(object? data)
    {
        return data is Utils.ViewModelBase;
    }
}