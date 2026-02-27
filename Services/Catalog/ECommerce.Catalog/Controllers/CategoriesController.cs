using ECommerce.Catalog.DTOs.CategoryDtos;
using ECommerce.Catalog.Entities;
using ECommerce.Catalog.Repositories.CategoryRepositories;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ECommerce.Catalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController(ICategoryRepository _categoryRepository) : ControllerBase
    {

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return Ok(categories.Adapt<List<ResultCategoryDto>>());


        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDto dto)
        {

            var category = dto.Adapt<Category>();
            await _categoryRepository.CreateAsync(category);
            return Created();


        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var category=await _categoryRepository.GetByIdAsync(id);

            if(category is null)
            {
                return BadRequest("Category not found bro");


            }

            return Ok(category.Adapt<ResultCategoryDto>());
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(string id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            if (category is null)
            {
                return BadRequest("Category not found");
            }

            await _categoryRepository.DeleteAsync(id);
            return Ok();


        }


        [HttpPut]
        public async Task<IActionResult> Update(UpdateCategoryDto dto)
        {

            var category = await _categoryRepository.GetByIdAsync(dto.Id);

            if (category is null)
            {
                return BadRequest("Category not found");
            }


            category =dto.Adapt<Category>();
            await _categoryRepository.UpdateAsync(category);
            return NoContent();

        }





    }
}
