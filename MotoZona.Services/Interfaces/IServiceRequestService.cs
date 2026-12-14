using MotoZona.Data.Entities;

namespace MotoZona.Services.Interfaces
{
    public interface IServiceRequestService
    {
        Task CreateAsync(ServiceRequest request);
        Task<List<ServiceRequest>> GetAllAsync();
        Task ToggleProcessedAsync(int id);
        Task DeleteAsync(int id);
        Task<int> CountNotProcessedAsync();
    }
}
