using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeToolTest.Model
{
    public class RecipeColumClass : ReactiveObject
    {
        public string Name { get; set; } = string.Empty;
        public DataTypeEnum typeEnum { get; set; }
        public int Offset { get; set; }
        public int DBid { get; set; }
        public float Mix { get; set; }
        public float Max { get; set; }
        public string DefultValue { get; set; } = string.Empty;
        private bool _isarray = false;
        public bool IsArray { get => _isarray; set => this.RaiseAndSetIfChanged(ref _isarray, value); }
        public int ArrayNum { get; set; }
        public int ArrayOffset { get; set; }

        public List<DataTypeEnum> AS { get; set; } = Enum.GetValues(typeof(DataTypeEnum)).Cast<DataTypeEnum>().ToList();
    }
}
