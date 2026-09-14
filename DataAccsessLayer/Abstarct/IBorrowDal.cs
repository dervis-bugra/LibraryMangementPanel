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
        Task<List<Borrow>> GetBorrowsWithDetailsAsync();
        Task<Borrow?> GetActiveBorrowByBookAsync(int bookId);
        Task<int> GetActiveBorrowCountAsync();
        Task<int> GetOverdueBorrowCountAsync();

    }
}
