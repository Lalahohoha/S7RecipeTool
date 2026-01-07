using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using System;
using System.Threading.Tasks;
using RecipeToolTest.ViewModels;

namespace RecipeToolTest.Views;

public partial class TextBoxView : UserControl
{
    public bool IsVisable { get { return model.IsVisable; } set { model.IsVisable = value; } }
    public string Title { get { return model.Title; } set { model.Title = value; } }
    public string Message { get { return model.MText; } set { model.MText = value; } }

    private TextBoxViewModel model = new TextBoxViewModel();
    public TextBoxView()
    {
        InitializeComponent();
        DataContext = model;
    }

    public async Task<(bool,string)> GetText()
    {
        var ITEM = DataContext as TextBoxViewModel;
        while (ITEM!.IsVisable)
        {
            if (ITEM.FinishEdit)
            {
               ITEM.IsVisable = false;
                ITEM.FinishEdit = false;
                return (true, ITEM.MText);
            }
            await Task.Delay(20);
        }
        return (false,string.Empty);
    }
}