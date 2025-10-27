using System;
using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using Utils;

namespace AvaloniaApp.ViewModels;

public partial class MainWindowViewModel : Utils.ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _viewModelBase = new LoadingViewModel();
    public MainWindowViewModel()
    {
        Assembly assembly = Assembly.LoadFrom("./Modules/Modul1.dll");
        
        Type type = assembly.GetType("Modul1.ViewModels.TesztModulViewModel");
        
        ViewModelBase viewModelBase = Activator.CreateInstance(type) as ViewModelBase;
        
        _viewModelBase = viewModelBase;
    }
}