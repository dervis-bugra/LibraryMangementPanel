using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DtoLayer.Members
{
     public class MemberUpdateDto
    {
        [Required]
        public int MemberID { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string? Phone { get; set; }
        public DateTime MembershipDate { get; set; }
    }
}
