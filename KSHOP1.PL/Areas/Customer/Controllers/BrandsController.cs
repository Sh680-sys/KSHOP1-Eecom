using KSHOP1.BLL.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KSHOP1.PL.Areas.Customer.Controllers
{
    [Route("api/[area]/[controller]")]
    [ApiController]   
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandService _brandService;

        public BrandsController(IBrandService brandService)
        {
            _brandService = brandService;
        }
        [HttpGet("")]
        public IActionResult GetAllBrands() => Ok(_brandService.GetAll(true));

        [HttpGet("{id}")]
        public IActionResult GetBrandById([FromRoute] int id)
        {
            var brand = _brandService.GetById(id);
            if (brand == null)
            {
                return NotFound();
            }
            return Ok(brand);
        }
    }
}
