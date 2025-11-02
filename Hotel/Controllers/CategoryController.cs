using Hotel.Applecation.IServices;
using Hotel.DTOs.CategoryDtos;
using Hotel.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }


        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllCategory()
        {

            var all = await categoryService.GetAllAsync();
            return Ok(all);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById( int id)
        {

            var all = await categoryService.GetById(id);
            return Ok(all);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCatDto cat)
        {
            var addedCat = cat.Adapt<Category>();
            if(cat != null) {
                var all = await categoryService.CreateAsync(addedCat);
                await categoryService.SaveChangesAsync();
                return Created();
            }
            else
            {
                return BadRequest();
            }
            
            
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id,CreateCatDto cat)
        {
            var addedCat = cat.Adapt<Category>();
            var updatedCat = await categoryService.GetById(id);
            if (cat != null)
            {
                var all = await categoryService.Update(addedCat);
                await categoryService.SaveChangesAsync();
                return Ok(all);
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var DeletedCat = await categoryService.GetById(id);
                  categoryService.DeleteAsync(DeletedCat);
                  await categoryService.SaveChangesAsync();
            return Ok();
            
        }




    }
}
