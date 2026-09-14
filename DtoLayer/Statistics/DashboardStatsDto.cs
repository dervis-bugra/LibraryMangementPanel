using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DtoLayer.Statistics
{
    public class DashboardStatsDto
    {
        public int BookCount { get; set; }
        public int CategoryCount { get; set; }
        public int MemberCount { get; set; }
        public int AnnouncementCount { get; set; }
        public int NewsletterSubscriberCount { get; set; }
        public int ActiveBorrowCount    { get; set; }
        public int OverdueBorrowCount { get; set; }
    }
}
