using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DtoLayer.Announcements
{
    
    public  class AnnouncementUpdateDto
    {
        [Required]
        public int AnnouncementID { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string Content { get; set; }
        public DateTime PublishDate { get; set; }
        public string? Image { get; set; }
    }
}
