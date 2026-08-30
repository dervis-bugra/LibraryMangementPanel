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

       public BorrowManager (IBorrowDal borrowDal) {_borrowDal = borrowDal;}
        public void TDelete(Borrow t)
        {
            _borrowDal.Delete(t);
        }

        public Borrow TGetById(int id)
        {
            return _borrowDal.GetById(id);
        }

        public List<Borrow> TGetList()
        {
            return _borrowDal.GetList();
        }

        public void TInsert(Borrow t)
        {
            _borrowDal.Insert(t);
        }

        public void TUpdate(Borrow t)
        {
           _borrowDal.Update(t);
        }
        public List<Borrow> TGetBorrowsWithDetails()
        {
            return _borrowDal.GetBorrowsWithDetails();
        }
        public void TBorrowBook(Borrow borrow)
        {
            var value = _borrowDal.GetActiveBorrowByBook(borrow.BookId);

            if (value != null)  throw new Exception("bu kitap şu an ödünç alınmış durumda"); 
            borrow.BorrowDate = DateTime.Now;
            borrow.DueDate = DateTime.Now.AddDays(15);
            borrow.ReturnDate = null;
            _borrowDal.Insert(borrow);
        }
        public void TReturnBook(int borrowId)
        {
            var idvalue = _borrowDal.GetById(borrowId);

            if (idvalue == null) throw new Exception("kayit bulunamadi");

            var datevalue = idvalue.ReturnDate;
            
            if (datevalue != null ) throw new Exception("bu kitap zaten iade edilmiş");

            idvalue.ReturnDate = DateTime.Now;

            _borrowDal.Update(idvalue);
        }
    }
}
