using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mapster;
using KASHOP.DAL.Models;
using KASHOP.DAL.DTO.Requests;


namespace KASHOP.BLL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryService(ICategoryRepository categoryRepository) { 
            _categoryRepository = categoryRepository;
        }

        public async Task<bool> CreateCategory(CategoryRequest categoryRequest)
        {
            if (categoryRequest != null)
            {
                var category = categoryRequest.Adapt<Category>();
                await _categoryRepository.CreateCategoryAsync(category);
                return true;
            }
            return false;
        }

        public async Task<List<CategoryResponse>> GetAllCategories()
        {
            var categories = await _categoryRepository.GetAllCategoriesAsync();
            var categoryResponses = categories.Adapt<List<CategoryResponse>>();
            return categoryResponses;
        }
    }
}
