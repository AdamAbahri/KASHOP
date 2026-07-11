using KASHOP.DAL.DTO.Requests;
using KASHOP.DAL.DTO.Responses;
using KASHOP.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace KASHOP.BLL.Services
{
    public interface ICategoryService
    {
        Task<List<CategoryResponse>> GetAllCategoriesAsync();
        Task<bool> CreateCategoryAsync(CategoryRequest categoryRequest);
        Task<CategoryResponse> GetCategoryAsync(Expression<Func<Category, bool>> filter);
        Task<bool> UpdateCategoryAsync(int id, CategoryRequest categoryRequest);
        Task<bool> DeleteCategoryAsync(int id);
    }
}
