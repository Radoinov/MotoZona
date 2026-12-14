using MotoZona.Data.Entities;

namespace MotoZona.Web.ViewModels
{
    public class HomeViewModel
    {
        public PageContent? Page { get; set; }
        public List<Motorcycle> Latest { get; set; } = new List<Motorcycle>();
        public List<Category> Categories { get; set; } = new List<Category>();
        public int NewCount { get; set; }
        public int UsedCount { get; set; }
        public int BrandsCount { get; set; }
    }
}
