using Library.DataAccsessLayer.Abstarct;
using Library.DataAccsessLayer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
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
        public  GenericRepository(LibraryContext context)
        {
            _context = context;
        }

        public async Task UpdateAsync(T entity)
        {
            _context.Set<T>().Update(entity);
             await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(T entity)
        {
            _context.Set<T>().Remove(entity);
           await _context.SaveChangesAsync();
        }
        public async Task<T?> GetByIdAsync(int id) 
        {
            return await _context.Set<T>().FindAsync(id);
        }
        public async Task InsertAsync(T t)
        {
           _context.Set<T>().Add(t);
            await _context.SaveChangesAsync();
        }

        public async Task<List<T>> GetListAsync()
        {
           return await _context.Set<T>().ToListAsync();
        }
        public async Task<int> GetCountAsync()
        {
           return await _context.Set<T>().CountAsync();
        }
    }
}
