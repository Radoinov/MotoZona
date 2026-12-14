using MotoZona.Data.Entities;
using MotoZona.Services.Models;

namespace MotoZona.Services.Interfaces
{
    public interface IOrderService
    {
        Task<OperationResult> CreateFromCartAsync(string userId, Order orderInfo);
        Task<List<Order>> GetUserOrdersAsync(string userId);
        Task<List<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(int id);
        Task ChangeStatusAsync(int id, OrderStatus status);
        Task<int> CountNewAsync();
    }
}
