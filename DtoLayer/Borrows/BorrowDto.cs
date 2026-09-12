using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DtoLayer.Borrows
{
    public class BorrowDto
    {
   
        public int BorrowId { get; set; }
   
        public int BookId { get; set; }

        public string? BookTitle { get; set; }
        public string? MemberFullName { get; set; }
   
        public int MemberID { get; set; }
   
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
