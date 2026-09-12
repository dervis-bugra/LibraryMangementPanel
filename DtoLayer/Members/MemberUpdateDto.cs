using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DtoLayer.Members
{
     public class MemberUpdateDto
    {
   
        public int MemberID { get; set; }
    
        public string FullName { get; set; }

        public string Email { get; set; }

        public string? Phone { get; set; }
        public DateTime MembershipDate { get; set; }
    }
}
