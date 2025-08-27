using AppCoreProject.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AppCoreProject.Entities;

namespace WebNewsApi.Controllers
{
    [Route("categories")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly CategoryService _categoryService;
        private readonly Serilog.ILogger _logger;
        public CategoriesController(CategoryService categoryService, Serilog.ILogger logger)
        {
            _categoryService = categoryService;
            _logger = logger;
        }

        [HttpGet("getAll")]
        public async Task<ActionResult<IEnumerable<Category>>> GetAll(int pageNumber = 1, int pageSize = 10)
        {
            var categories = await _categoryService.GetCategoriesPagedAsync(pageNumber, pageSize);
            _logger.Information("@GetAllCategory", categories);

            if (categories == null || !categories.Any())
            {
                return NotFound();
            }

          
            return Ok(new
            {
                items = categories,
                totalCount = await _categoryService.GetTotalCategoriesCountAsync()
            });
        }

        [HttpGet("getAllNoPage")]
        public async Task<ActionResult<IEnumerable<Category>>> GetAllNoPage()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();

            if (categories == null || !categories.Any())
            {
                return NotFound();
            }


            return Ok(categories);
        }

        [HttpGet("getById/{id}")]
        public async Task<ActionResult<Category>> GetById(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            
            return Ok(category);
        }

        [HttpPost("create")]
        public async Task<ActionResult> Create(Category category)
        {
            await _categoryService.AddCategoryAsync(category);
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Category category)
        {
            var existingCategory = await _categoryService.GetCategoryByIdAsync(id);
            if (existingCategory == null)
            {
                return NotFound("Category không tồn tại.");
            }

            existingCategory.Name = category.Name;

            try
            {
                await _categoryService.UpdateCategoryAsync(existingCategory);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Lỗi khi cập nhật danh mục: " + ex.Message);
            }
        }

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _categoryService.DeleteCategoryAsync(id);
            return NoContent();
        }
    }
}
