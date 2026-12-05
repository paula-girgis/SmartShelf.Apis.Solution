using Microsoft.EntityFrameworkCore;
using SmartShelf.Core.Interfaces;
using SmartShelf.Repository.Data.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartShelf.Repository.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private protected readonly ApplicationDbContext dbContext;

        public GenericRepository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task AddAsync(T entity)
        {
            await dbContext.AddAsync(entity);
            await dbContext.SaveChangesAsync();

        }

        public async Task<int> DeleteAsync(T entity)
        {
            dbContext.Remove(entity);
            return await dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var entities = await dbContext.Set<T>().AsNoTracking().ToListAsync();
            return entities;

        }

        public async Task<T?> GetByIdAsync(int id)
        {
            var entity = await dbContext.Set<T>().FindAsync(id);
            return entity;
        }

        public async Task<int> UpdateAsync(T entity)
        {
            dbContext.Update(entity);
            return await dbContext.SaveChangesAsync();
        }


    }
}
