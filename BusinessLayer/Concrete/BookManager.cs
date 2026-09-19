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
    public class BookManager : IBookService
    {
        private readonly IBookDal _bookDal;

        public BookManager(IBookDal bookDal)
        {
            _bookDal = bookDal;
        }
        public async Task TInsertAsync(Book t)
        {
          await _bookDal.InsertAsync(t);
           
        }
        public async Task TUpdateAsync(Book t)
        {
            await _bookDal.UpdateAsync(t);
           
        }
        public async Task TDeleteAsync(Book t)
        {
            await _bookDal.DeleteAsync(t);
            
        }
        public async Task<Book?> TGetByIdAsync(int id)
        {
            return await _bookDal.GetByIdAsync(id);
        }

        public async Task<List<Book>> TGetListAsync()
        {
            return await _bookDal.GetListAsync();
        }
        public async Task<List<Book>> TGetBooksWithCategoryAsync()
        {
            
        return await _bookDal.GetBooksWithCategoryAsync();
        }
        public async Task<(List<Book> Items, int TotalCount)> TGetPagedBookAsync(int page, int pageSize, string? search = null, int? categoryId = null)
        {
            return await _bookDal.GetPagedBookAsync(page, pageSize,search,categoryId);
        }
        public async Task<int> TGetCountAsync()
        {
            return await _bookDal.GetCountAsync();
        }
    }
}
