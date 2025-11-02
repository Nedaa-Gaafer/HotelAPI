using Hotel.Applecation.Contracts;
using Hotel.Applecation.IServices;
using Hotel.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hotel.Applecation.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitWork unitWork;
        public CategoryService(IUnitWork unitWork)
        {
            this.unitWork = unitWork;
        }

        public async Task<Category> CreateAsync(Category cat)
        {
            return await unitWork.CategoryRepository.CreateAsync(cat);
        }

        public void DeleteAsync(Category cat)
        {
            unitWork.CategoryRepository.DeleteAsync(cat);
        }

        [Authorize]
        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await (await unitWork.CategoryRepository.GetAllAsync()).ToListAsync();
        }

        public async Task<Category> GetById(int Id)
        {
            return await unitWork.CategoryRepository.GetById(Id);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await unitWork.CategoryRepository.SaveChangesAsync();
        }

        public async Task<Category> Update(Category cat)
        {
            var updatedCat = await unitWork.CategoryRepository.Update(cat);
            return updatedCat;
        }
    }
}
