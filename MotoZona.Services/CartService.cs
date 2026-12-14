using Microsoft.EntityFrameworkCore;
using MotoZona.Data;
using MotoZona.Data.Entities;
using MotoZona.Services.Interfaces;
using MotoZona.Services.Models;

namespace MotoZona.Services
{
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext db;

        public CartService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public async Task<List<CartItem>> GetItemsAsync(string userId)
        {
            return await db.CartItems
                .Include(c => c.Motorcycle)
                .ThenInclude(m => m!.Brand)
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }

        public async Task<OperationResult> AddAsync(string userId, int motorcycleId)
        {
            var motorcycle = await db.Motorcycles.FindAsync(motorcycleId);
            if (motorcycle == null)
                return OperationResult.Fail("Моторът не е намерен.");

            if (motorcycle.Quantity <= 0)
                return OperationResult.Fail("Моторът не е наличен в момента.");

            var item = await db.CartItems
                .FirstOrDefaultAsync(c => c.UserId == userId && c.MotorcycleId == motorcycleId);

            if (item == null)
            {
                item = new CartItem { UserId = userId, MotorcycleId = motorcycleId, Quantity = 1 };
                db.CartItems.Add(item);
            }
            else
            {
                if (item.Quantity >= motorcycle.Quantity)
                    return OperationResult.Fail("Няма повече бройки от този мотор.");
                item.Quantity++;
            }

            await db.SaveChangesAsync();
            return OperationResult.Ok();
        }

        public async Task UpdateQuantityAsync(string userId, int cartItemId, int quantity)
        {
            var item = await db.CartItems
                .Include(c => c.Motorcycle)
                .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId);
            if (item == null)
                return;

            if (quantity <= 0)
            {
                db.CartItems.Remove(item);
            }
            else
            {
                // Не може да се поръчат повече бройки от наличните
                item.Quantity = Math.Min(quantity, item.Motorcycle!.Quantity);
            }
            await db.SaveChangesAsync();
        }

        public async Task RemoveAsync(string userId, int cartItemId)
        {
            var item = await db.CartItems
                .FirstOrDefaultAsync(c => c.Id == cartItemId && c.UserId == userId);
            if (item != null)
            {
                db.CartItems.Remove(item);
                await db.SaveChangesAsync();
            }
        }

        public async Task<int> CountAsync(string userId)
        {
            return await db.CartItems
                .Where(c => c.UserId == userId)
                .SumAsync(c => c.Quantity);
        }
    }
}
