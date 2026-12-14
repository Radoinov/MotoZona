using MotoZona.Data.Entities;

namespace MotoZona.Web.ViewModels
{
    public class DashboardViewModel
    {
        public int MotorcyclesCount { get; set; }
        public int NewCount { get; set; }
        public int UsedCount { get; set; }
        public int CategoriesCount { get; set; }
        public int BrandsCount { get; set; }
        public int NewOrdersCount { get; set; }
        public int ServiceRequestsCount { get; set; }
        public List<Order> LatestOrders { get; set; } = new List<Order>();
    }
}
