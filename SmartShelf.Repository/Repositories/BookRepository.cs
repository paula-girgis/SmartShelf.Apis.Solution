using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SmartShelf.Core.Entities;
using SmartShelf.Core.Interfaces;
using SmartShelf.Repository.Data.Context;

namespace SmartShelf.Repository.Repositories
{
    public class BookRepository : GenericRepository<Book>, IBookRepository
    {
        public BookRepository(ApplicationDbContext dbContext):base(dbContext)
        {

        }

        public async Task<Book?> GetByIdWithCategoryAsync(string id)
        {
           return await dbContext.Books.Include(b => b.Category).FirstOrDefaultAsync(b => b.Id == id);
        }

    }

}
