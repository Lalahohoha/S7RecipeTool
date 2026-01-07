using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeToolTest.Model
{
    public class RecipeDefineClass
    {
        public string Name { get; set; } = string.Empty;
        public DateTime time { get; set; }
        public List<RecipeColumSaveClass> ColumClasses { get; set; } = new List<RecipeColumSaveClass>();
    }
}
