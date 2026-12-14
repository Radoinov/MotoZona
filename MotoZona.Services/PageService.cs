using Microsoft.EntityFrameworkCore;
using MotoZona.Data;
using MotoZona.Data.Entities;
using MotoZona.Services.Interfaces;

namespace MotoZona.Services
{
    public class PageService : IPageService
    {
        private readonly ApplicationDbContext db;

        public PageService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public async Task<List<PageContent>> GetAllAsync()
        {
            return await db.PageContents.OrderBy(p => p.Id).ToListAsync();
        }

        public async Task<PageContent?> GetByKeyAsync(string key)
        {
            return await db.PageContents.FirstOrDefaultAsync(p => p.Key == key);
        }

        public async Task<PageContent?> GetByIdAsync(int id)
        {
            return await db.PageContents.FindAsync(id);
        }

        public async Task UpdateAsync(int id, string title, string content)
        {
            var page = await db.PageContents.FindAsync(id);
            if (page == null)
                return;

            page.Title = title;
            page.Content = content;
            page.UpdatedOn = DateTime.Now;
            await db.SaveChangesAsync();
        }
    }
}
