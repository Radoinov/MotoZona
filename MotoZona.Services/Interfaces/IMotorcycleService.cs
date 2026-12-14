using MotoZona.Data.Entities;
using MotoZona.Services.Models;

namespace MotoZona.Services.Interfaces
{
    public interface IMotorcycleService
    {
        Task<List<Motorcycle>> SearchAsync(MotorcycleFilter filter);
        Task<List<Motorcycle>> GetLatestAsync(int count);
        Task<Motorcycle?> GetByIdAsync(int id);
        Task<List<Motorcycle>> GetSimilarAsync(Motorcycle motorcycle, int count);
        Task CreateAsync(Motorcycle motorcycle);
        Task UpdateAsync(Motorcycle motorcycle);
        Task<OperationResult> DeleteAsync(int id);
        Task<int> CountAsync(bool? isNew);
    }
}
