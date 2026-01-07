using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeToolTest.Model
{
    public class ModelClass
    {
        public string Name { get; set; } = string.Empty;
        public DateTime Time { get; set; }
        public string? Location { get; set; } = string.Empty;
    }
}
