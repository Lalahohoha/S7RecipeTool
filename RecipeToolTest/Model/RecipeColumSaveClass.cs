using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeToolTest.Model
{
    public class RecipeColumSaveClass
    {
        public string Name { get; set; } = string.Empty;
        public DataTypeEnum typeEnum { get; set; }
        public int Offset { get; set; }
        public int DBid { get; set; }
        public float Mix { get; set; }
        public float Max { get; set; }
        public string DefultValue { get; set; } = string.Empty;
        public bool IsArray { get; set; }
        public int ArrayNum { get; set; }
        public int ArrayOffset { get; set; }
    }
}
