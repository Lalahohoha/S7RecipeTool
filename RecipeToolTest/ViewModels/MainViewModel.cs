using Avalonia.Controls;
using ReactiveUI;
using System.Collections;
using System.Collections.Generic;
using RecipeToolTest.Views;

namespace RecipeToolTest.ViewModels;

public class MainViewModel : ViewModelBase
{
    private UserControl _uc = new UserControl();
    private int _index = 0;

    public UserControl userControl { get => _uc; set => this.RaiseAndSetIfChanged(ref _uc, value); }
    public int Index { get => _index; set => this.RaiseAndSetIfChanged(ref _index, value); }

    private List<UserControl> list = new List<UserControl>();

    public MainViewModel()
    {
        list.Add(new ColumDefineView { DataContext = new ColumDefineModel() });
        list.Add(new SettingView { DataContext = new SettingViewModel() });
        list.Add(new EditView { DataContext = new EditViewModel() });
        userControl = list[2];
    }

    public void OpenCDV()
    {
        
        userControl = list[0];
    }

    public void OpenSV()
    {
        userControl = list[1];
    }

    public void OpenEV()
    {
        userControl = list[2];
    }
}
