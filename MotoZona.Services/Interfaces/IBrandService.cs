using MotoZona.Data.Entities;
using MotoZona.Services.Models;

namespace MotoZona.Services.Interfaces
{
    public interface IBrandService
    {
        Task<List<Brand>> GetAllAsync();
        Task<List<Brand>> GetAllWithMotorcyclesAsync();
        Task<Brand?> GetByIdAsync(int id);
        Task CreateAsync(Brand brand);
        Task UpdateAsync(Brand brand);
        Task<OperationResult> DeleteAsync(int id);
    }
}
