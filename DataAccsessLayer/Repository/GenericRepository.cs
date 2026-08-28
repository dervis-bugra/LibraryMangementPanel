using Library.DataAccsessLayer.Abstarct;
using Library.DataAccsessLayer.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DataAccsessLayer.Repository
{
    public class GenericRepository<T> : IGenericDal<T> where T : class
    {
     protected readonly LibraryContext _context;
        public GenericRepository(LibraryContext context)
        {
            _context = context;
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
            _context.SaveChanges();
        }
        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
            _context.SaveChanges();
        }
        public T GetById(int id)
        {
            return _context.Set<T>().Find(id);
        }
        public void Insert(T t)
        {
           _context.Set<T>().Add(t);
            _context.SaveChanges();
        }

        public List<T> GetList()
        {
           return _context.Set<T>().ToList();
        }
    }
}
