using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DtoLayer.Borrows
{
    public class BorrowAddDto
    {
        [Required]
        public int BookId { get; set; }

        [Required]
        public int MemberID { get; set; }
     
  
    }
}
