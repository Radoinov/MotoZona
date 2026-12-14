using Microsoft.AspNetCore.Mvc;
using MotoZona.Services.Interfaces;
using MotoZona.Services.Models;
using MotoZona.Web.ViewModels;

namespace MotoZona.Web.Controllers
{
    // Публични страници "Нови мотори", "Употребявани мотори" и детайли за мотор
    public class MotorcyclesController : Controller
    {
        private readonly IMotorcycleService motorcycleService;
        private readonly ICategoryService categoryService;
        private readonly IBrandService brandService;

        public MotorcyclesController(IMotorcycleService motorcycleService,
            ICategoryService categoryService, IBrandService brandService)
        {
            this.motorcycleService = motorcycleService;
            this.categoryService = categoryService;
            this.brandService = brandService;
        }

        // GET: /Motorcycles/New
        public async Task<IActionResult> New(MotorcycleFilter filter)
        {
            filter.IsNew = true;
            var model = await BuildList(filter, "Нови мотори",
                "Чисто нови мотори с пълна фабрична гаранция", "New");
            return View("List", model);
        }

        // GET: /Motorcycles/Used
        public async Task<IActionResult> Used(MotorcycleFilter filter)
        {
            filter.IsNew = false;
            var model = await BuildList(filter, "Употребявани мотори",
                "Проверени мотори втора употреба на добри цени", "Used");
            return View("List", model);
        }

        // GET: /Motorcycles/All - търсене във всички мотори
        public async Task<IActionResult> All(MotorcycleFilter filter)
        {
            filter.IsNew = null;
            var model = await BuildList(filter, "Всички мотори",
                "Резултати от търсенето", "All");
            return View("List", model);
        }

        // GET: /Motorcycles/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var motorcycle = await motorcycleService.GetByIdAsync(id);
            if (motorcycle == null)
                return NotFound();

            var model = new MotorcycleDetailsViewModel
            {
                Motorcycle = motorcycle,
                Similar = await motorcycleService.GetSimilarAsync(motorcycle, 3)
            };
            return View(model);
        }

        private async Task<MotorcycleListViewModel> BuildList(MotorcycleFilter filter,
            string title, string subtitle, string action)
        {
            return new MotorcycleListViewModel
            {
                Title = title,
                Subtitle = subtitle,
                Action = action,
                Filter = filter,
                Motorcycles = await motorcycleService.SearchAsync(filter),
                Categories = await categoryService.GetAllAsync(),
                Brands = await brandService.GetAllAsync()
            };
        }
    }
}
