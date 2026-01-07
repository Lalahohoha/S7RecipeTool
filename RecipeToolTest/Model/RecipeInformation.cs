using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;

namespace RecipeToolTest.Model
{
    public class RecipeInformation
    {
        public RecipeDefineClass? RecipeDefine { get; set; }
        public EditFileEnum? Class { get; set; }
        public string? Password { get; set; }
        public ObservableCollection<RecipeEditRow> RecipeRows { get; set; } = new();

        public void BuildRecipeRows()
        {
            RecipeRows.Clear();
            foreach (var item in RecipeDefine!.ColumClasses)
            {
                if (item.IsArray)
                {
                    var EditRow = new RecipeEditRow(item.Name + "[*]", item.typeEnum, item.Mix, item.Max,string.Empty, item.IsArray);
                    for (var i = 0; i < item.ArrayNum; i++)
                    {
                        EditRow.Children.Add(new RecipeEditRow(item.Name + $"[{i}]", item.typeEnum, item.Mix, item.Max, item.DefultValue,false));
                    }
                    RecipeRows.Add(EditRow);
                }
                else
                {
                    RecipeRows.Add(new RecipeEditRow(item.Name, item.typeEnum, item.Mix, item.Max, item.DefultValue, false));
                }
            }
        }
    }
}
