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
        var category = await _categoryRepository.GetOneAsync(filter, new string[] { nameof(Category.CategoryTranslations) });
        return category.Adapt<CategoryResponse>();
        }

        public async Task<bool> UpdateCategoryAsync(int id,CategoryRequest request)
        {
            var category = await _categoryRepository.GetOneAsync(c => c.Id == id, new string[] { nameof(Category.CategoryTranslations) });

            if (category == null)
                return false;

            foreach (var requestTranslation in request.CategoryTranslations)
            {
                var translation = category.CategoryTranslations
                    .FirstOrDefault(t =>
                        t.Language == requestTranslation.Language);

                if (translation != null)
                {
                    translation.Name = requestTranslation.Name;
                }
                else
                {
                    category.CategoryTranslations.Add(
                        new CategoryTranslation
                        {
                            Name = requestTranslation.Name,
                            Language = requestTranslation.Language
                        });
                }
            }

            await _categoryRepository.UpdateAsync(category);

            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var entity = await _categoryRepository.GetOneAsync(c => c.Id == id);
            if (entity == null)
                return false;
            return await _categoryRepository.DeleteAsync(entity);
        }

        
    }
}
