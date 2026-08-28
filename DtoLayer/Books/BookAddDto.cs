using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Library.DtoLayer.Books
{
    public class BookAddDto
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Author { get; set; }
        public string ISBN { get; set; }
        public int PageCount { get; set; }
        public int PublishYear { get; set; }
        public string? CoverImage { get; set; }
        public string? Summary { get; set; }
        public int CategoryID { get; set; }
    }
}
