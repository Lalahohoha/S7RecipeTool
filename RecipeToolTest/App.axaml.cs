using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using System;
using System.IO;
using RecipeToolTest.Model;
using RecipeToolTest.ViewModels;
using RecipeToolTest.Views;

namespace RecipeToolTest;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
        try
        {
            if (TryGetResource("加号", ActualThemeVariant, out var RESULT1))
            {
                IconClass.points = RESULT1 as Geometry;
            }
            if (TryGetResource("edit_settings_regular", ActualThemeVariant, out var RESULT2))
            {
                IconClass.UnlockIcon = RESULT2 as Geometry;
            }
            if (TryGetResource("锁lock_shield_regular", ActualThemeVariant, out var RESULT3))//锁lock_shield_regular
            {
                IconClass.LockIcon = RESULT3 as Geometry;
            }
        }
        catch
        { }
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            FileBaseDirectory.FileDirectory = AppDomain.CurrentDomain.BaseDirectory + @"File";
            FileBaseDirectory.RecipeDirectory = AppDomain.CurrentDomain.BaseDirectory + @"Recipe";
            if (!Directory.Exists(FileBaseDirectory.FileDirectory))
            { Directory.CreateDirectory(FileBaseDirectory.FileDirectory); }
            if (!Directory.Exists(FileBaseDirectory.RecipeDirectory))
            { Directory.CreateDirectory(FileBaseDirectory.RecipeDirectory); }
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel()
            };
            
            //desktop.MainWindow.StorageProvider
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            if (OperatingSystem.IsAndroid())
            {
                FileBaseDirectory.FileDirectory = AppDomain.CurrentDomain.BaseDirectory + @"/File";
                FileBaseDirectory.RecipeDirectory = AppDomain.CurrentDomain.BaseDirectory + @"/Recipe";
                if (!Directory.Exists(FileBaseDirectory.FileDirectory))
                { Directory.CreateDirectory(FileBaseDirectory.FileDirectory); }
                if (!Directory.Exists(FileBaseDirectory.RecipeDirectory))
                { Directory.CreateDirectory(FileBaseDirectory.RecipeDirectory); }
            }
            singleViewPlatform.MainView = new MainView
            {
                DataContext = new MainViewModel()
            };
             
        }

        base.OnFrameworkInitializationCompleted();
    }
}
