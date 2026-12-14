using Microsoft.EntityFrameworkCore;
using MotoZona.Data;
using MotoZona.Data.Entities;
using MotoZona.Services.Interfaces;
using MotoZona.Services.Models;

namespace MotoZona.Services
{
    public class BrandService : IBrandService
    {
        private readonly ApplicationDbContext db;

        public BrandService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public async Task<List<Brand>> GetAllAsync()
        {
            return await db.Brands.OrderBy(b => b.Name).ToListAsync();
        }

        // Марките заедно с техните мотори (за страницата "Марки и модели")
        public async Task<List<Brand>> GetAllWithMotorcyclesAsync()
        {
            return await db.Brands
                .Include(b => b.Motorcycles)
                .ThenInclude(m => m.Category)
                .OrderBy(b => b.Name)
                .ToListAsync();
        }

        public async Task<Brand?> GetByIdAsync(int id)
        {
            return await db.Brands.FindAsync(id);
        }

        public async Task CreateAsync(Brand brand)
        {
            db.Brands.Add(brand);
            await db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Brand brand)
        {
            db.Brands.Update(brand);
            await db.SaveChangesAsync();
        }

        public async Task<OperationResult> DeleteAsync(int id)
        {
            var brand = await db.Brands.FindAsync(id);
            if (brand == null)
                return OperationResult.Fail("Марката не е намерена.");

            if (await db.Motorcycles.AnyAsync(m => m.BrandId == id))
                return OperationResult.Fail("Марката не може да бъде изтрита, защото има мотори от нея.");

            db.Brands.Remove(brand);
            await db.SaveChangesAsync();
            return OperationResult.Ok();
        }
    }
}
