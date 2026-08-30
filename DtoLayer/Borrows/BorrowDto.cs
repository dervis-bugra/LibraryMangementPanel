using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DtoLayer.Borrows
{
    public class BorrowDto
    {
        [Required]
        public int BorrowId { get; set; }
        [Required]
        public int BookId { get; set; }

        public string? BookTitle { get; set; }
        public string? MemberFullName { get; set; }
        [Required]
        public int MemberID { get; set; }
        [Required]
        public DateTime BorrowDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
