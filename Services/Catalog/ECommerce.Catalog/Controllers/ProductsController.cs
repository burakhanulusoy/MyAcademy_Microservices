using ECommerce.Catalog.DTOs.ProductDtos;
using ECommerce.Catalog.Entities;
using ECommerce.Catalog.Repositories.ProductRepositories;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Catalog.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductRepository _productRepository ) : ControllerBase
    {

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products=await _productRepository.GetAllAsync();
            return Ok(products.Adapt<List<ResultProductDto>>());
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateProductDto dto)
        {
            var product = dto.Adapt<Product>();
            await _productRepository.CreateAsync(product);
            return Created();


        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product is null)
            {
                return BadRequest("Product not found bro");


            }

            return Ok(product.Adapt<ResultProductDto>());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product is null)
            {
                return BadRequest("product not found");
            }

            await _productRepository.DeleteAsync(id);
            return NoContent();


        }



        [HttpPut]
        public async Task<IActionResult> Update(UpdateProductDto dto)
        {

            var product = await _productRepository.GetByIdAsync(dto.Id);

            if (product is null)
            {
                return BadRequest("Category not found");
            }


            product = dto.Adapt<Product>();
            await _productRepository.UpdateAsync(product);
            return NoContent();

        }

    }
}
