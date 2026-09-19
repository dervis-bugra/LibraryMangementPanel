using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DtoLayer.Categorys
{
    public class CategoryUpdateDto
    {

        public int CategoryID { get; set; }
      
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? IconClass { get; set; }
    }
}
