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
    public class AnnouncementManager : IAnnouncementService
    {
        private readonly IAnnouncementDal _announcementDal;

        public AnnouncementManager(IAnnouncementDal announcementDal)
        {
            _announcementDal = announcementDal;
        }
        public async Task TDeleteAsync(Announcement t)
        {
          await _announcementDal.DeleteAsync(t);
        }

        public async Task<Announcement?> TGetByIdAsync(int id)
        {
           return await _announcementDal.GetByIdAsync(id);
        }

        public async  Task<List<Announcement>> TGetListAsync()
        {
            return await _announcementDal.GetListAsync();
        }

        public async Task TInsertAsync(Announcement t)
        {
            await _announcementDal.InsertAsync(t);
        }

        public async Task TUpdateAsync(Announcement t)
        {
           await _announcementDal.UpdateAsync(t);
        }
        public async Task<int> TGetCountAsync()
        {
            return await _announcementDal.GetCountAsync();
        }
    }
}
