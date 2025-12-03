using ECommerce.Models;
using ECommerce.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _productService;
        private readonly CategoryService categoryService;
        public ProductController(ProductService productService, CategoryService categoryService)
        {
            _productService = productService;
            this.categoryService = categoryService;
        }

        [HttpGet("getFeaturedProducts")]
        public async Task<IActionResult> GetFeaturedProducts()
        {
            return Ok(await _productService.GetFeaturedProductsAsync());
        }

        [HttpGet("getCategoryNames")]
        public async Task<IActionResult> GetCategoryNames()
        {
            return Ok(await categoryService.GetCategoryNamesAsync());
        }


        [HttpPost("getAllProductsbyCategories")]
        public async Task<IActionResult> GetAllProducts([FromBody] List<string> categoryNames)
        {

            if (categoryNames == null || !categoryNames.Any())
            {
                return BadRequest("Category list is empty or null.");
            }

            var products = await _productService.GetAllProductsAsync(categoryNames);

            if (products == null || !products.Any())
            {
                return BadRequest("One or more category names are invalid.");
            }

            return Ok(products);


        }

        [HttpGet("getProductById/{id}")]
        public async Task<IActionResult> GetProductById(string id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound(new { message = "Product not found." });
            }
            return Ok(product);
        }

    }
}
