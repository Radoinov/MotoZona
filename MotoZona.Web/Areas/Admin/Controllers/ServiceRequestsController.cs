using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MotoZona.Data;
using MotoZona.Services.Interfaces;

namespace MotoZona.Web.Areas.Admin.Controllers
{
    // Заявки за сервиз и запитвания от клиенти
    [Area("Admin")]
    [Authorize(Roles = DbSeeder.AdminRole)]
    public class ServiceRequestsController : Controller
    {
        private readonly IServiceRequestService requestService;

        public ServiceRequestsController(IServiceRequestService requestService)
        {
            this.requestService = requestService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await requestService.GetAllAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int id)
        {
            await requestService.ToggleProcessedAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await requestService.DeleteAsync(id);
            TempData["Success"] = "Заявката е изтрита.";
            return RedirectToAction(nameof(Index));
        }
    }
}
