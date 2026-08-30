using Library.DataAccsessLayer.Abstarct;
using Library.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.BusinessLayer.Abstract
{
    public interface IBorrowService : IGenericService<Borrow>
    {
        List<Borrow> TGetBorrowsWithDetails();
        void  TBorrowBook(Borrow borrow);
     
        void TReturnBook(int borrowId);
    }
}
