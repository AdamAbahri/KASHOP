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
using System.Linq.Expressions;


namespace KASHOP.BLL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryService(ICategoryRepository categoryRepository) { 
            _categoryRepository = categoryRepository;
        }

        public async Task<bool> CreateCategoryAsync(CategoryRequest categoryRequest)
        {
            if (categoryRequest != null)
            {
                var category = categoryRequest.Adapt<Category>();
                await _categoryRepository.CreateAsync(category);
                return true;
            }
            return false;
        }
        public async Task<List<CategoryResponse>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync(new string[] { 
            nameof(Category.CategoryTranslations)
            });
            var categoryResponses = categories.Adapt<List<CategoryResponse>>();
            return categoryResponses;
        }
        public async Task<CategoryResponse> GetCategoryAsync(Expression<Func<Category, bool>> filter) { 
        var category = await _categoryRepository.GetOne(filter, new string[] { nameof(Category.CategoryTranslations) });
        return category.Adapt<CategoryResponse>();
        }
        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var entity = await _categoryRepository.GetOne(c => c.Id == id);
            if (entity == null)
                return false;
            return await _categoryRepository.Delete(entity);
        }
    }
}
