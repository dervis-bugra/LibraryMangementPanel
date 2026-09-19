using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DtoLayer.NewsletterSubscribers
{
    public class NewsletterSubscriberDto
    {
        public int NewsletterSubscriberID { get; set; }
        public string Email { get; set; } = string.Empty;
    }
}
