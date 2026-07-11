using KASHOP.BLL.Services;
using KASHOP.DAL.Data;
using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using KASHOP.DAL.Repository;
using KASHOP.PL.Resources;
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace KASHOP.PL.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IStringLocalizer<SharedResources> _localizer;
        private readonly ICategoryService _categoryService;
        public CategoriesController(IStringLocalizer<SharedResources> localizer, ICategoryService categoryService)
        {
            _localizer = localizer;
            _categoryService = categoryService;
        }
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {   
            var categories = await _categoryService.GetAllCategoriesAsync();
            return Ok(new {_localizer["Success"].Value, categories });
        }

        [HttpPost("")]
        public async Task<IActionResult> Create(CategoryRequest request) {         
            var result = await _categoryService.CreateCategoryAsync(request);
            if (result)
            {
                return Ok(_localizer["Success"].Value);
            }
            else
            {
                return BadRequest(_localizer["Error"].Value);
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var category = await _categoryService.GetCategoryAsync(c => c.Id == id);
            if (category != null)
            {
                return Ok(new { _localizer["Success"].Value, category });
            }
            else
            {
                return NotFound(_localizer["NotFound"].Value);
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, CategoryRequest request)
        {
            var result = await _categoryService.UpdateCategoryAsync(id, request);
            if (result)
            {
                return Ok(_localizer["Success"].Value);
            }
            else
            {
                return NotFound(_localizer["NotFound"].Value);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var result = await _categoryService.DeleteCategoryAsync(id);
            if (result)
            {
                return Ok(_localizer["Success"].Value);
            }
            else
            {
                return NotFound(_localizer["NotFound"].Value);
            }
        }
    }
}
