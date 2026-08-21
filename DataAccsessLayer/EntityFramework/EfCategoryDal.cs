using Library.DataAccsessLayer.Abstarct;
using Library.DataAccsessLayer.Context;
using Library.DataAccsessLayer.Repository;
using Library.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.DataAccsessLayer.EntityFramework
{
    public class EfCategoryDal: GenericRepository<Category> , ICategoryDal
    {
        public EfCategoryDal(LibraryContext context) : base(context)
        {
        }
    }
}
