using Microsoft.EntityFrameworkCore;
using MotoZona.Data;
using MotoZona.Data.Entities;
using MotoZona.Services.Interfaces;

namespace MotoZona.Services
{
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly ApplicationDbContext db;

        public ServiceRequestService(ApplicationDbContext db)
        {
            this.db = db;
        }

        public async Task CreateAsync(ServiceRequest request)
        {
            request.CreatedOn = DateTime.Now;
            request.IsProcessed = false;
            db.ServiceRequests.Add(request);
            await db.SaveChangesAsync();
        }

        public async Task<List<ServiceRequest>> GetAllAsync()
        {
            return await db.ServiceRequests
                .OrderBy(r => r.IsProcessed)
                .ThenByDescending(r => r.CreatedOn)
                .ToListAsync();
        }

        public async Task ToggleProcessedAsync(int id)
        {
            var request = await db.ServiceRequests.FindAsync(id);
            if (request != null)
            {
                request.IsProcessed = !request.IsProcessed;
                await db.SaveChangesAsync();
            }
        }

        public async Task DeleteAsync(int id)
        {
            var request = await db.ServiceRequests.FindAsync(id);
            if (request != null)
            {
                db.ServiceRequests.Remove(request);
                await db.SaveChangesAsync();
            }
        }

        public async Task<int> CountNotProcessedAsync()
        {
            return await db.ServiceRequests.CountAsync(r => !r.IsProcessed);
        }
    }
}
