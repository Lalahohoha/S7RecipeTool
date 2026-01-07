using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using RecipeToolTest.Model;
using RecipeToolTest.ViewModels;

namespace RecipeToolTest.Views;

public partial class ColumDefineView : UserControl
{
    public ColumDefineView()
    {
        InitializeComponent();
    }

    public void ChoseRow(object sender, SelectionChangedEventArgs e)
    {
        var ITEM = DataContext as ColumDefineModel;
        var SendData = sender as DataGrid;
        ITEM!.SelectedRow = SendData?.SelectedItem as RecipeColumClass;
        ITEM.Index = SendData!.SelectedIndex;
    }

    public void ChoseFile(object sender, SelectionChangedEventArgs e)
    {
        var ITEM = DataContext as ColumDefineModel;
        var SendData = sender as DataGrid;
        ITEM!.SelectedFile = SendData?.SelectedItem as ModelClass;
        if (SendData!.SelectedItem != null)
        {
            ITEM.LoadFile(SendData.SelectedItem as ModelClass);
        }
    }
}