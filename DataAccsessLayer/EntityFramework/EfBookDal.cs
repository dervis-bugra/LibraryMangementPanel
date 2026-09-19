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
        public async Task<(List<Book> Items, int TotalCount)> GetPagedBookAsync(int page, int pageSize, string? search = null, int? categoryId = null)
        {
         IQueryable<Book> book = _context.Books.Include(b => b.Category);
         if (!string.IsNullOrEmpty(search))
            {
               book = book.Where(b => b.Title.Contains(search) || b.Author.Contains(search)|| b.ISBN.Contains(search));
            }
            if (categoryId != null)
            {
                book = book.Where(b => b.CategoryID == categoryId);
            }
                var count = await book.CountAsync();
        var items = await book.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
                return (items,  count);

        }
      
    } 
}
