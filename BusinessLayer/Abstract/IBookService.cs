using Library.EntityLayer.Entities;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.BusinessLayer.Abstract
{
    public interface IBookService : IGenericService<Book>
    {
        Task<List<Book>> TGetBooksWithCategoryAsync();

        Task<(List<Book> Items, int TotalCount)> TGetPagedBookAsync(int page, int pageSize , string search = null,int? categoryId=null);
       
    }
}
