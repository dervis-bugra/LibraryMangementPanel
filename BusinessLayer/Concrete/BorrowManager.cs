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
    public class BorrowManager : IBorrowService
    {
        private readonly IBorrowDal _borrowDal;

        public BorrowManager(IBorrowDal borrowDal) { _borrowDal = borrowDal; }
        public async Task TDeleteAsync(Borrow t)
        {
            await _borrowDal.DeleteAsync(t);
        }

        public async Task<Borrow?> TGetByIdAsync(int id)
        {
            return await _borrowDal.GetByIdAsync(id);
        }

        public async Task<List<Borrow>> TGetListAsync()
        {
            return await _borrowDal.GetListAsync();
        }

        public async Task TInsertAsync(Borrow t)
        {
            await _borrowDal.InsertAsync(t);
        }

        public async Task TUpdateAsync(Borrow t)
        {
            await _borrowDal.UpdateAsync(t);
        }
        public async Task<List<Borrow>> TGetBorrowsWithDetailsAsync()
        {
            return await _borrowDal.GetBorrowsWithDetailsAsync();
        }
        public async Task TBorrowBookAsync(Borrow borrow)
        {
            var value = await _borrowDal.GetActiveBorrowByBookAsync(borrow.BookId);

            if (value != null) throw new Exception("bu kitap şu an ödünç alınmış durumda");
            borrow.BorrowDate = DateTime.Now;
            borrow.DueDate = DateTime.Now.AddDays(15);
            borrow.ReturnDate = null;
            await _borrowDal.InsertAsync(borrow);
        }
        public async Task TReturnBookAsync(int borrowId)
        {
            var idvalue = await _borrowDal.GetByIdAsync(borrowId);

            if (idvalue == null) throw new Exception("kayit bulunamadi");

            var datevalue = idvalue.ReturnDate;

            if (datevalue != null) throw new Exception("bu kitap zaten iade edilmiş");

            idvalue.ReturnDate = DateTime.Now;

            await _borrowDal.UpdateAsync(idvalue);
        }
        public async Task<int> TGetCountAsync()
        {
            return await _borrowDal.GetCountAsync();
        }
        public async Task<int> TGetActiveBorrowCountAsync()
        {
            return await _borrowDal.GetActiveBorrowCountAsync();
        }
        public async Task<int> TGetOverdueBorrowCountAsync()
        {
            return await _borrowDal.GetOverdueBorrowCountAsync();
        }
    }
}