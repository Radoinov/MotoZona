using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MotoZona.Data;
using MotoZona.Services.Interfaces;
using MotoZona.Web.ViewModels;

namespace MotoZona.Web.Areas.Admin.Controllers
{
    // Начална страница на администраторския панел
    [Area("Admin")]
    [Authorize(Roles = DbSeeder.AdminRole)]
    public class DashboardController : Controller
    {
        private readonly IMotorcycleService motorcycleService;
        private readonly ICategoryService categoryService;
        private readonly IBrandService brandService;
        private readonly IOrderService orderService;
        private readonly IServiceRequestService requestService;

        public DashboardController(IMotorcycleService motorcycleService, ICategoryService categoryService,
            IBrandService brandService, IOrderService orderService, IServiceRequestService requestService)
        {
            this.motorcycleService = motorcycleService;
            this.categoryService = categoryService;
            this.brandService = brandService;
            this.orderService = orderService;
            this.requestService = requestService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel
            {
                MotorcyclesCount = await motorcycleService.CountAsync(null),
                NewCount = await motorcycleService.CountAsync(true),
                UsedCount = await motorcycleService.CountAsync(false),
                CategoriesCount = (await categoryService.GetAllAsync()).Count,
                BrandsCount = (await brandService.GetAllAsync()).Count,
                NewOrdersCount = await orderService.CountNewAsync(),
                ServiceRequestsCount = await requestService.CountNotProcessedAsync(),
                LatestOrders = (await orderService.GetAllAsync()).Take(5).ToList()
            };
            return View(model);
        }
    }
}
