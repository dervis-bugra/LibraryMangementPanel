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
        public async Task TDeleteAsync(NewsletterSubscriber t)
        {
            await _newsletterSubscriberDal.DeleteAsync(t);
        }

        public async Task <NewsletterSubscriber?> TGetByIdAsync(int id)
        {
            return await _newsletterSubscriberDal.GetByIdAsync(id);
        }

        public async Task<List<NewsletterSubscriber>> TGetListAsync()
        {
            return await _newsletterSubscriberDal.GetListAsync();
        }

        public async Task TInsertAsync(NewsletterSubscriber t)
        {
            await _newsletterSubscriberDal.InsertAsync(t);
        }

        public async Task TUpdateAsync(NewsletterSubscriber t)
        {
            await _newsletterSubscriberDal.UpdateAsync(t);
        }
        public async Task<int> TGetCountAsync()
        {
            return await _newsletterSubscriberDal.GetCountAsync();
        }
    }
}
