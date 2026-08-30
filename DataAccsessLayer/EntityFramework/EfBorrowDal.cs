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

        public List<Borrow> GetBorrowsWithDetails()
        {
            return _context.Borrows.Include(b => b.Book).Include(b=>b.Member).ToList();
        }
        public Borrow? GetActiveBorrowByBook(int bookId)
        {
            return _context.Borrows
                .FirstOrDefault(x => x.BookId == bookId && x.ReturnDate == null);
        }
    }
}
