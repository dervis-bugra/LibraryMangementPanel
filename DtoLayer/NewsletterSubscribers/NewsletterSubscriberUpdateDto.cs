using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DtoLayer.NewsletterSubscribers
{
    public class NewsletterSubsicriberUpdateDto
    {
        [Required]
        public int NewsletterSubscriberID { get; set; }
        [Required]
        public string Email { get; set; }
    }
}