using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MotoZona.Services.Interfaces;
using MotoZona.Web.ViewModels;

namespace MotoZona.Web.Controllers
{
    // Начална страница
    public class HomeController : Controller
    {
        private readonly IMotorcycleService motorcycleService;
        private readonly ICategoryService categoryService;
        private readonly IBrandService brandService;
        private readonly IPageService pageService;

        public HomeController(IMotorcycleService motorcycleService, ICategoryService categoryService,
            IBrandService brandService, IPageService pageService)
        {
            this.motorcycleService = motorcycleService;
            this.categoryService = categoryService;
            this.brandService = brandService;
            this.pageService = pageService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new HomeViewModel
            {
                Page = await pageService.GetByKeyAsync("home"),
                Latest = await motorcycleService.GetLatestAsync(6),
                Categories = await categoryService.GetAllAsync(),
                NewCount = await motorcycleService.CountAsync(true),
                UsedCount = await motorcycleService.CountAsync(false),
                BrandsCount = (await brandService.GetAllAsync()).Count
            };
            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
