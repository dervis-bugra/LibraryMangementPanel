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
    
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }
        public DateTime MembershipDate { get; set; }
    }
}
