using Microsoft.EntityFrameworkCore;
using MotoZona.Data;
using MotoZona.Data.Entities;
using MotoZona.Services.Interfaces;
using MotoZona.Services.Models;

namespace MotoZona.Services
{
    public class MotorcycleService : IMotorcycleService
    {
        private readonly ApplicationDbContext db;

        public MotorcycleService(ApplicationDbContext db)
        {
            this.db = db;
        }

        // Търсене на мотори по филтър
        public async Task<List<Motorcycle>> SearchAsync(MotorcycleFilter filter)
        {
            var query = db.Motorcycles
                .Include(m => m.Brand)
                .Include(m => m.Category)
                .AsQueryable();

            if (filter.IsNew.HasValue)
                query = query.Where(m => m.IsNew == filter.IsNew.Value);

            if (filter.CategoryId.HasValue)
                query = query.Where(m => m.CategoryId == filter.CategoryId.Value);

            if (filter.BrandId.HasValue)
                query = query.Where(m => m.BrandId == filter.BrandId.Value);

            if (filter.MaxPrice.HasValue)
                query = query.Where(m => m.Price <= filter.MaxPrice.Value);

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                string text = filter.Search.Trim();
                query = query.Where(m => m.Model.Contains(text) || m.Brand!.Name.Contains(text));
            }

            // Сортиране
            switch (filter.Sort)
            {
                case "price_asc":
                    query = query.OrderBy(m => m.Price);
                    break;
                case "price_desc":
                    query = query.OrderByDescending(m => m.Price);
                    break;
                case "year":
                    query = query.OrderByDescending(m => m.Year);
                    break;
                default:
                    query = query.OrderByDescending(m => m.CreatedOn).ThenBy(m => m.Id);
                    break;
            }

            return await query.ToListAsync();
        }

        public async Task<List<Motorcycle>> GetLatestAsync(int count)
        {
            return await db.Motorcycles
                .Include(m => m.Brand)
                .Include(m => m.Category)
                .Where(m => m.Quantity > 0)
                .OrderByDescending(m => m.IsNew)
                .ThenByDescending(m => m.CreatedOn)
                .ThenBy(m => m.Id)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Motorcycle?> GetByIdAsync(int id)
        {
            return await db.Motorcycles
                .Include(m => m.Brand)
                .Include(m => m.Category)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        // Подобни мотори - от същата категория
        public async Task<List<Motorcycle>> GetSimilarAsync(Motorcycle motorcycle, int count)
        {
            return await db.Motorcycles
                .Include(m => m.Brand)
                .Where(m => m.CategoryId == motorcycle.CategoryId && m.Id != motorcycle.Id)
                .Take(count)
                .ToListAsync();
        }

        public async Task CreateAsync(Motorcycle motorcycle)
        {
            motorcycle.CreatedOn = DateTime.Now;
            // Новите мотори нямат пробег
            if (motorcycle.IsNew)
                motorcycle.Mileage = 0;

            db.Motorcycles.Add(motorcycle);
            await db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Motorcycle motorcycle)
        {
            if (motorcycle.IsNew)
                motorcycle.Mileage = 0;

            db.Motorcycles.Update(motorcycle);
            await db.SaveChangesAsync();
        }

        public async Task<OperationResult> DeleteAsync(int id)
        {
            var motorcycle = await db.Motorcycles.FindAsync(id);
            if (motorcycle == null)
                return OperationResult.Fail("Моторът не е намерен.");

            // Ако моторът е бил поръчван, не го трием, за да не се развалят поръчките
            if (await db.OrderItems.AnyAsync(oi => oi.MotorcycleId == id))
                return OperationResult.Fail("Моторът присъства в поръчки и не може да бъде изтрит. Можете да зададете наличност 0.");

            // Махаме го от количките на клиентите
            var cartItems = db.CartItems.Where(c => c.MotorcycleId == id);
            db.CartItems.RemoveRange(cartItems);

            db.Motorcycles.Remove(motorcycle);
            await db.SaveChangesAsync();
            return OperationResult.Ok();
        }

        public async Task<int> CountAsync(bool? isNew)
        {
            if (isNew.HasValue)
                return await db.Motorcycles.CountAsync(m => m.IsNew == isNew.Value);
            return await db.Motorcycles.CountAsync();
        }
    }
}
