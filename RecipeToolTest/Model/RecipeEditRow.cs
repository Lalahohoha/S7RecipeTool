using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RecipeToolTest.ViewModels;
using RecipeToolTest.Views;

namespace RecipeToolTest.Model
{
    public class RecipeEditRow
    {
        private RecipeRowViewModel _model = new RecipeRowViewModel();

        public RecipeRowViewModel Model { get {return _model; } set { _model = value; DefultValue = value.Value; } }
        public string Name { get { if (Model == null) { return string.Empty; } else { return Model.Name; } } set { if (value != null) { Model.Name = value; } } }
        public DataTypeEnum typeEnum { get { if (Model == null) { return DataTypeEnum.Bool; } else { return Model.typeEnum; } } set { if (value != DataTypeEnum.Bool) Model.typeEnum = value; } }
        public float MixV { get { if (Model == null) { return 0; } else { return Model.Mix; } } set { if (Model != null) { Model.Mix = value; } } }
        public float MaxV { get { if (Model == null) { return 0; } else { return Model.Max; } } set { if (Model != null) { Model.Max = value; } } }
        public string DefultValue { get { if (Model == null) { return string.Empty; } else { return Model.DefultValue; } } set { if (value != null) { Model.Value = Model.DefultValue = value; } } }
        public bool Isarray { get { if (Model == null) { return false;} else { return !Model.Visible; } } set { if (Model != null) { Model!.Visible = !value; } } }
        public ObservableCollection<RecipeEditRow> Children { get; set; } = new();

        public RecipeEditRow(string N, DataTypeEnum TE, float mix, float max, string DV, bool IA)
        {
            Name = N;
            typeEnum = TE;
            MixV = mix;
            MaxV = max;
            DefultValue = DV;
            Isarray = IA;
            Model.LoadModel(this);
            //Children.CollectionChanged += ChildrenChanged;
            //Value.DataContext = model;
        }
    }
}
