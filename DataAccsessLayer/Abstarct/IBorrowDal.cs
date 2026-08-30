using Library.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DataAccsessLayer.Abstarct
{
    public interface IBorrowDal : IGenericDal<Borrow>
    {
        List<Borrow> GetBorrowsWithDetails();
        Borrow? GetActiveBorrowByBook(int bookId);
    }
}
