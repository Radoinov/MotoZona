using Microsoft.AspNetCore.Mvc;
using MotoZona.Services.Interfaces;

namespace MotoZona.Web.Controllers
{
    // Страница "Марки и модели"
    public class BrandsController : Controller
    {
        private readonly IBrandService brandService;

        public BrandsController(IBrandService brandService)
        {
            this.brandService = brandService;
        }

        public async Task<IActionResult> Index()
        {
            var brands = await brandService.GetAllWithMotorcyclesAsync();
            return View(brands);
        }
    }
}
