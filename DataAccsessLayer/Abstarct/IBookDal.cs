using Library.DataAccsessLayer.Context;
using Library.DataAccsessLayer.Repository;
using Library.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DataAccsessLayer.Abstarct
{
    public interface IBookDal: IGenericDal<Book>
    {
      Task <List<Book>> GetBooksWithCategoryAsync();
        Task<(List<Book> Items, int TotalCount)> GetPagedBookAsync(int page, int pageSize, string? search = null, int? categoryId=null);
    }
}
