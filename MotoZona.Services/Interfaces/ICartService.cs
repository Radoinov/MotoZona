using MotoZona.Data.Entities;
using MotoZona.Services.Models;

namespace MotoZona.Services.Interfaces
{
    public interface ICartService
    {
        Task<List<CartItem>> GetItemsAsync(string userId);
        Task<OperationResult> AddAsync(string userId, int motorcycleId);
        Task UpdateQuantityAsync(string userId, int cartItemId, int quantity);
        Task RemoveAsync(string userId, int cartItemId);
        Task<int> CountAsync(string userId);
    }
}
