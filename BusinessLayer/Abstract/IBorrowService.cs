using Library.DataAccsessLayer.Abstarct;
using Library.EntityLayer.Entities;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.BusinessLayer.Abstract
{
    public interface IBorrowService : IGenericService<Borrow>
    {
        Task<List<Borrow>> TGetBorrowsWithDetailsAsync();
        Task TBorrowBookAsync(Borrow borrow);
     
        Task TReturnBookAsync(int borrowId);
        Task<int> TGetActiveBorrowCountAsync();
        Task<int> TGetOverdueBorrowCountAsync();

    }
}
