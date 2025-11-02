using Hotel.Applecation.Contracts;
using Hotel.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.DAL.Infrastructure
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly HotelDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(HotelDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<T> CreateAsync(T entity)
        {
            return (await _context.AddAsync(entity)).Entity;
        }

        public void DeleteAsync(T entity)
        {
            entity.IsDeleted = true;
        }

        public async Task<IQueryable<T>> GetAllAsync()
        {
            return await Task.FromResult(_dbSet);
        }


        public async Task<T?> GetById(int Id)
        {
            return await (_dbSet.FindAsync(Id));
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<T> Update(T entity)
        {
            _context.Update(entity);
            return await Task.FromResult(entity);
        }
    }
}
