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
    public class MemberManager : IMemberService
    {
        private readonly IMemberDal _memberDal;

        public MemberManager(IMemberDal memberDal)
        {
            _memberDal = memberDal;
        }
        public async Task TDeleteAsync(Member t)
        {
           await _memberDal.DeleteAsync(t);
        }

        public async Task<Member?> TGetByIdAsync(int id)
        {
           return await _memberDal.GetByIdAsync(id);
        }

        public async Task<List<Member>> TGetListAsync()
        {
            return await _memberDal.GetListAsync();
        }

        public async Task TInsertAsync(Member t)
        {
            await _memberDal.InsertAsync(t);
        }

        public async Task TUpdateAsync(Member t)
        {
            await _memberDal.UpdateAsync(t);
        }
        public async Task<int> TGetCountAsync()
        {
            return await _memberDal.GetCountAsync();
        }
    }
}
