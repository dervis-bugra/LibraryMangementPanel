using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DtoLayer.Borrows
{
    public class BorrowAddDto
    {

        public int BookId { get; set; }


        public int MemberID { get; set; }


    }
}
