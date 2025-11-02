using Hotel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Applecation.IServices
{
    public  interface ICategoryService
    {
        public Task<IEnumerable<Category>> GetAllAsync();
        public Task<Category> CreateAsync(Category cat);
        public Task<Category> GetById(int Id);
        public Task<Category> Update(Category cat);
        public void DeleteAsync(Category cat);
        public Task<int> SaveChangesAsync();
    }
}
