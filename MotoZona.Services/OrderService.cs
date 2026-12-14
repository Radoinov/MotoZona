using Microsoft.EntityFrameworkCore;
using MotoZona.Data;
using MotoZona.Data.Entities;
using MotoZona.Services.Interfaces;
using MotoZona.Services.Models;

namespace MotoZona.Services
{
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext db;

        public OrderService(ApplicationDbContext db)
        {
            this.db = db;
        }

        // Създава поръчка от всичко, което е в количката на клиента
        public async Task<OperationResult> CreateFromCartAsync(string userId, Order orderInfo)
        {
            var cartItems = await db.CartItems
                .Include(c => c.Motorcycle)
                .ThenInclude(m => m!.Brand)
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (cartItems.Count == 0)
                return OperationResult.Fail("Количката е празна.");

            // Проверяваме дали има достатъчно бройки
            foreach (var item in cartItems)
            {
                if (item.Quantity > item.Motorcycle!.Quantity)
                    return OperationResult.Fail("Няма достатъчно бройки от " + item.Motorcycle.FullName + ".");
            }

            var order = new Order
            {
                UserId = userId,
                FullName = orderInfo.FullName,
                Phone = orderInfo.Phone,
                Address = orderInfo.Address,
                Note = orderInfo.Note,
                CreatedOn = DateTime.Now,
                Status = OrderStatus.New
            };

            foreach (var item in cartItems)
            {
                order.Items.Add(new OrderItem
                {
                    MotorcycleId = item.MotorcycleId,
                    MotorcycleName = item.Motorcycle!.FullName,
                    Price = item.Motorcycle.Price,
                    Quantity = item.Quantity
                });

                // Намаляваме наличността
                item.Motorcycle.Quantity -= item.Quantity;
            }

            order.Total = order.Items.Sum(i => i.Price * i.Quantity);

            db.Orders.Add(order);
            db.CartItems.RemoveRange(cartItems);
            await db.SaveChangesAsync();

            return OperationResult.Ok(order.Id);
        }

        public async Task<List<Order>> GetUserOrdersAsync(string userId)
        {
            return await db.Orders
                .Include(o => o.Items)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedOn)
                .ToListAsync();
        }

        public async Task<List<Order>> GetAllAsync()
        {
            return await db.Orders
                .Include(o => o.Items)
                .OrderByDescending(o => o.CreatedOn)
                .ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await db.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task ChangeStatusAsync(int id, OrderStatus status)
        {
            var order = await db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
            if (order == null)
                return;

            // При отказ връщаме бройките обратно в наличност
            if (status == OrderStatus.Cancelled && order.Status != OrderStatus.Cancelled)
            {
                foreach (var item in order.Items)
                {
                    var motorcycle = await db.Motorcycles.FindAsync(item.MotorcycleId);
                    if (motorcycle != null)
                        motorcycle.Quantity += item.Quantity;
                }
            }

            order.Status = status;
            await db.SaveChangesAsync();
        }

        public async Task<int> CountNewAsync()
        {
            return await db.Orders.CountAsync(o => o.Status == OrderStatus.New);
        }
    }
}
