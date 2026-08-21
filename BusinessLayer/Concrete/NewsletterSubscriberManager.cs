using Library.BusinessLayer.Abstract;
using Library.DataAccsessLayer.Abstarct;
using Library.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.BusinessLayer.Concrete
{
    public class NewsletterSubscriberManager : INewsletterSubscriberService
    {
        private readonly INewsletterSubscriberDal _newsletterSubscriberDal;

        public NewsletterSubscriberManager(INewsletterSubscriberDal newsletterSubscriberDal)
        {
            _newsletterSubscriberDal = newsletterSubscriberDal;
        }
        public void TDelete(NewsletterSubscriber t)
        {
            _newsletterSubscriberDal.Delete(t);
        }

        public NewsletterSubscriber TGetById(int id)
        {
            return _newsletterSubscriberDal.GetById(id);
        }

        public List<NewsletterSubscriber> TGetList()
        {
            return _newsletterSubscriberDal.GetList();
        }

        public void TInsert(NewsletterSubscriber t)
        {
            _newsletterSubscriberDal.Insert(t);
        }

        public void TUpdate(NewsletterSubscriber t)
        {
            _newsletterSubscriberDal.Update(t);
        }
    }
}
