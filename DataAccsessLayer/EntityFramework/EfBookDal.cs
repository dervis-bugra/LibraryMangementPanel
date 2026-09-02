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
    public class EfBookDal : GenericRepository<Book> , IBookDal
    {
        public EfBookDal(LibraryContext context) : base(context)
        {
        }

        public async Task<List<Book>> GetBooksWithCategoryAsync()
        {
            return await _context.Books.Include(b => b.Category).ToListAsync();
        }
    }
}
