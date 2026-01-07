using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ReactiveUI;
using System.Collections.Specialized;
using System.Threading.Tasks;
using RecipeToolTest.Model;
using RecipeToolTest.ViewModels;

namespace RecipeToolTest.Views;

public partial class MessageView : UserControl
{
    public bool IsVisable { get { return model.IsVisable; } set { model.IsVisable = value; } }
    public string Title { get { return model.Title; } set { model.Title = value; } }
    public string Message { get { return model.Message; } set { model.Message = value; } }
    public bool CanCancel { get { return model.CanCancel; } set { model.CanCancel = value; } }


    //自定义属性
    //public static readonly StyledProperty<bool> Visable = AvaloniaProperty.Register<MessageView, bool>(nameof(IsVisable));

    private MessageViewModel model = new MessageViewModel();

    public MessageView()
    {
        InitializeComponent();
        DataContext = model;
    }

    public async Task<bool> GetResult()
    {
        var ITEM = DataContext as MessageViewModel;
        while (ITEM!.IsVisable)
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
}