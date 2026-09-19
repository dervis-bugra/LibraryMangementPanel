using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DtoLayer.Announcements
{
    
    public  class AnnouncementUpdateDto
    {
        public int AnnouncementID { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime PublishDate { get; set; }
        public string? Image { get; set; }
    }
}
