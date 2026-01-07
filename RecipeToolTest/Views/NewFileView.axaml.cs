using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System.Threading.Tasks;
using RecipeToolTest.ViewModels;

namespace RecipeToolTest.Views;

public partial class NewFileView : UserControl
{
    public bool IsVisable { get { return model.IsVisable; } set { model.IsVisable = value; } }
    public string FileName { get { return model.Name; } set { model.Name = value; } }
    public string Password { get { return model.Password; } set { model.Password = value; } }
    private int Index { get { return model.Index; } set { model.Index = value; } }
    public string address { get { return model.Address; } set { model.Address = value; } }

    private NewFileViewModels model = new NewFileViewModels();

    public NewFileView()
    {
        InitializeComponent();
        DataContext = model;
    }

    public async Task<bool> GetResult()
    {
        var ITEM = this.model;
        while (ITEM.IsVisable)
        {
            if (!ITEM.IsOK)
            {
                ITEM.IsVisable = false;
                ITEM.IsOK = true;
                return false;
            }
            await Task.Delay(20);
        }
        return true;
    }

    private void ComboBox_SelectionChanged(object? sender, Avalonia.Controls.SelectionChangedEventArgs e)
    {
        var CB = sender as ComboBox;
        Index = CB!.SelectedIndex;
    }
}