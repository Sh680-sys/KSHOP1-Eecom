using KSHOP1.BLL.Services.Interface;
using KSHOP1.DAL.DTOs.Requests;
using KSHOP1.DAL.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KSHOP1.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase

    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet("")]
        public IActionResult GetAllCategories() =>  Ok(_categoryService.GetAll());
        
        [HttpGet("{id}")]
        public IActionResult GetCategoryById([FromRoute] int id)
        {
            var category = _categoryService.GetById(id);
            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }
        [HttpPost("")]
        public IActionResult CreateCategory([FromBody] CategoryRequest categoryRequest)
        {
            var id = _categoryService.Create(categoryRequest);
            return CreatedAtAction(nameof(GetCategoryById), new { id = id }, null);
        }

            [HttpPatch("{id}")]
        public IActionResult UpdateCategory([FromRoute] int id, [FromBody] CategoryRequest categoryRequest)
        {
            var result = _categoryService.Update(id, categoryRequest);
            return result > 0 ? Ok() : NotFound();

        }
        [HttpPatch("ToggleStatus/{id}")]
        public IActionResult ToggleStatus([FromRoute] int id)
        {
            var result = _categoryService.ToogleStatus(id);
            return result ? Ok(new {message ="Status Toggled"}) : NotFound();
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteCategory([FromRoute] int id)
        {
            var result = _categoryService.Delete(id);
            return result > 0 ? Ok() : NotFound();
        }





    }
}
