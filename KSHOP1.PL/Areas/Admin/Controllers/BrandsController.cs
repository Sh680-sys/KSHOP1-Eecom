using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KSHOP1.PL.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,SuperAdmain")]
    public class BrandsController : ControllerBase
    {
        private readonly IBrandService _brandService;

        public BrandsController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        [HttpGet("")]
        public IActionResult GetAllBrands()
        {
            return Ok(_brandService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetBrandById([FromRoute] int id)
        {
            var brand = _brandService.GetById(id);
            if (brand == null)
                return NotFound();

            return Ok(brand);
        }

        [HttpPost("")]
        public async Task<IActionResult> CreateBrand([FromForm] BrandRequest brandRequest)
        {
            var id = await _brandService.CreateWithFileAsync(brandRequest);
            return CreatedAtAction(nameof(GetBrandById), new { id = id }, null);
        }

        [HttpPatch("{id}")]
        public IActionResult UpdateBrand([FromRoute] int id, [FromBody] BrandRequest brandRequest)
        {
            var result = _brandService.Update(id, brandRequest);
            return result > 0 ? Ok() : NotFound();
        }

        [HttpPatch("ToggleStatus/{id}")]
        public IActionResult ToggleStatus([FromRoute] int id)
        {
            var result = _brandService.ToogleStatus(id);
            return result ? Ok(new { message = "Status Toggled" }) : NotFound();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteBrand([FromRoute] int id)
        {
            var result = _brandService.Delete(id);
            return result > 0 ? Ok() : NotFound();
        }
    }
}
