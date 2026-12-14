using MotoZona.Data.Entities;
using MotoZona.Services.Models;

namespace MotoZona.Web.ViewModels
{
    // Данни за страниците "Нови мотори" и "Употребявани мотори"
    public class MotorcycleListViewModel
    {
        public string Title { get; set; } = "";
        public string Subtitle { get; set; } = "";
        public string Action { get; set; } = "";
        public MotorcycleFilter Filter { get; set; } = new MotorcycleFilter();
        public List<Motorcycle> Motorcycles { get; set; } = new List<Motorcycle>();
        public List<Category> Categories { get; set; } = new List<Category>();
        public List<Brand> Brands { get; set; } = new List<Brand>();
    }

    public class MotorcycleDetailsViewModel
    {
        public Motorcycle Motorcycle { get; set; } = new Motorcycle();
        public List<Motorcycle> Similar { get; set; } = new List<Motorcycle>();
    }
}
