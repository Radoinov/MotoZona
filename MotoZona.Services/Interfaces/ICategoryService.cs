using MotoZona.Data.Entities;
using MotoZona.Services.Models;

namespace MotoZona.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync();
        Task<Category?> GetByIdAsync(int id);
        Task CreateAsync(Category category);
        Task UpdateAsync(Category category);
        Task<OperationResult> DeleteAsync(int id);
    }
}
