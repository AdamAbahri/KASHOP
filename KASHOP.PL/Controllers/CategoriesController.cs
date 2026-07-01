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
            var categories = await _categoryService.GetAllCategories();
            return Ok(new {_localizer["Success"].Value, categories });
        }

        [HttpPost("")]
        public async Task<IActionResult> Create(CategoryRequest request) {         
            var result = await _categoryService.CreateCategory(request);
            if (result)
            {
                return Ok(_localizer["Success"].Value);
            }
            else
            {
                return BadRequest(_localizer["Error"].Value);
            }
        } 
    }
}
