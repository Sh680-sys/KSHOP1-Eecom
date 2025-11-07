using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KSHOP1.PL.Areas.Admin.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Area("Admin")]
    //[Authorize(Roles = "Admin,SuperAdmain")]

    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        [HttpGet("")]
        public async Task<IActionResult> GetAllProducts([FromQuery] int pageNumber=1, [FromQuery] int pageSize = 5) 
        {
            var products = _productService.GetAllProducts(Request, false, pageNumber, pageSize);
            return Ok(products);
        }
           
        
        [HttpPost("")]
        public async Task<IActionResult> CreateProduct([FromForm] ProductRequest productRequest)
        {
            var product = await _productService.CreateWithFileAsync(productRequest);
            return Ok(product);
        }


    }
}

