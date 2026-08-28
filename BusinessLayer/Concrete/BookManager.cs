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
        public void TInsert(Book t)
        {
           _bookDal.Insert(t);
           
        }
        public void TUpdate(Book t)
        {
            _bookDal.Update(t);
           
        }
        public void TDelete(Book t)
        {
            _bookDal.Delete(t);
            
        }
        public Book TGetById(int id)
        {
            return _bookDal.GetById(id);
        }

        public List<Book> TGetList()
        {
           return _bookDal.GetList();
        }
        public List<Book> TGetBooksWithCategory()
        {
            
        return _bookDal.GetBooksWithCategory();
        }
    }
}
