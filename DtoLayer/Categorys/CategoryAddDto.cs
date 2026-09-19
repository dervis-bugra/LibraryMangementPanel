using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DtoLayer.Categorys
{
    public class CategoryAddDto
    {
    
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? IconClass { get; set; }
    }
}
