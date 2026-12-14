using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MotoZona.Data;
using MotoZona.Data.Entities;
using MotoZona.Services.Interfaces;

namespace MotoZona.Web.Areas.Admin.Controllers
{
    // Преглед на поръчките и смяна на статуса им
    [Area("Admin")]
    [Authorize(Roles = DbSeeder.AdminRole)]
    public class OrdersController : Controller
    {
        private readonly IOrderService orderService;

        public OrdersController(IOrderService orderService)
        {
            this.orderService = orderService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await orderService.GetAllAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await orderService.GetByIdAsync(id);
            if (order == null)
                return NotFound();
            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int id, OrderStatus status)
        {
            await orderService.ChangeStatusAsync(id, status);
            TempData["Success"] = "Статусът на поръчката е променен.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
