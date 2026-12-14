using MotoZona.Data.Entities;

namespace MotoZona.Services.Interfaces
{
    public interface IPageService
    {
        Task<List<PageContent>> GetAllAsync();
        Task<PageContent?> GetByKeyAsync(string key);
        Task<PageContent?> GetByIdAsync(int id);
        Task UpdateAsync(int id, string title, string content);
    }
}
