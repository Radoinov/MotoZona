using Microsoft.EntityFrameworkCore;
using MotoZona.Data;
using MotoZona.Data.Entities;
using MotoZona.Services.Interfaces;
using MotoZona.Services.Models;

namespace MotoZona.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext db;

        public CategoryService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await db.Categories
                .Include(c => c.Motorcycles)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await db.Categories.FindAsync(id);
        }

        public async Task CreateAsync(Category category)
        {
            db.Categories.Add(category);
            await db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            db.Categories.Update(category);
            await db.SaveChangesAsync();
        }

        public async Task<OperationResult> DeleteAsync(int id)
        {
            var category = await db.Categories.FindAsync(id);
            if (category == null)
                return OperationResult.Fail("Категорията не е намерена.");

            // Не трием категория, в която има мотори
            if (await db.Motorcycles.AnyAsync(m => m.CategoryId == id))
                return OperationResult.Fail("Категорията не може да бъде изтрита, защото в нея има мотори.");

            db.Categories.Remove(category);
            await db.SaveChangesAsync();
            return OperationResult.Ok();
        }
    }
}
