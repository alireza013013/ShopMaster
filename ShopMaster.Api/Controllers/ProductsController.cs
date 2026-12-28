using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShopMaster.Application.Services.Products;
using ShopMaster.Domain.Entities;

namespace ShopMaster.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController(IProductService productService) : ControllerBase
    {

        [HttpGet]   
        public async Task<ActionResult<List<Product>>> GetAll()
        {
            var products = await productService.GetAllAsync();

            return Ok(products);
        }

        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<Product?>> GetById(Guid id)
        {     
            var product = await productService.GetByIdAsync(id);

            if (product is null)
               return NotFound();

            return Ok(product);
        }
    }
}
