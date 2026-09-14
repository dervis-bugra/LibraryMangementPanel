using Library.DataAccsessLayer.Abstarct;
using Library.DataAccsessLayer.Context;
using Library.DataAccsessLayer.Repository;
using Library.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DataAccsessLayer.EntityFramework
{
    public class EfBorrowDal: GenericRepository<Borrow>, IBorrowDal
    {
        public EfBorrowDal(LibraryContext context) : base(context) { }

        public async Task<List<Borrow>> GetBorrowsWithDetailsAsync()
        {
            return await _context.Borrows.Include(b => b.Book).Include(b=>b.Member).ToListAsync();
        }
        public async Task<Borrow?> GetActiveBorrowByBookAsync(int bookId)
        {
            return await _context.Borrows
                .FirstOrDefaultAsync(x => x.BookId == bookId && x.ReturnDate == null);
        }
        public async Task<int> GetActiveBorrowCountAsync()
        {
            return await _context.Borrows.CountAsync(b => b.ReturnDate == null);

        }
        public async Task<int> GetOverdueBorrowCountAsync()
        {
            var today = DateTime.Now;
            return await _context.Borrows.CountAsync(b => b.ReturnDate == null && b.DueDate < today);
        }
    }
}
