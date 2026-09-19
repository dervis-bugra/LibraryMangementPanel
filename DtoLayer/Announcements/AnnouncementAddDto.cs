using System;
using System.Collections.Generic;

using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DtoLayer.Announcements
{
    public class AnnouncementAddDto
    {

   
        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;
        public DateTime PublishDate { get; set; }
        public string? Image { get; set; }
    }
}
