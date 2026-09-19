using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DtoLayer.Books
{
    public class BookDto
    {
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int PageCount { get; set; }
        public int PublishYear { get; set; }
        public string? CoverImage { get; set; }
        public string? Summary { get; set; }

        public int CategoryID { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
