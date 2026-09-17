using Library.DataAccsessLayer.Abstarct;
using Library.DataAccsessLayer.Context;
using Library.DataAccsessLayer.Repository;
using Library.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DataAccsessLayer.EntityFramework
{
    public class EfNewsletterSubscriberDal: GenericRepository<NewsletterSubscriber> , INewsletterSubscriberDal
    {
        public EfNewsletterSubscriberDal(LibraryContext context) : base(context)
        {
        }
    }
}
