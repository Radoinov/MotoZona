using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MotoZona.Data;
using MotoZona.Services.Interfaces;
using MotoZona.Web.ViewModels;

namespace MotoZona.Web.Controllers
{
    // Количка и поръчки - само за регистрирани клиенти
    [Authorize(Roles = DbSeeder.ClientRole)]
    public class CartController : Controller
    {
        private readonly ICartService cartService;
        private readonly IOrderService orderService;
        private readonly UserManager<IdentityUser> userManager;

        public CartController(ICartService cartService, IOrderService orderService,
            UserManager<IdentityUser> userManager)
        {
            this.cartService = cartService;
            this.orderService = orderService;
            this.userManager = userManager;
        }

        private string UserId => userManager.GetUserId(User)!;

        // GET: /Cart
        public async Task<IActionResult> Index()
        {
            var items = await cartService.GetItemsAsync(UserId);
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int id)
        {
            var result = await cartService.AddAsync(UserId, id);
            if (result.Success)
                TempData["Success"] = "Моторът е добавен в количката.";
            else
                TempData["Error"] = result.Error;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, int quantity)
        {
            await cartService.UpdateQuantityAsync(UserId, id, quantity);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            await cartService.RemoveAsync(UserId, id);
            TempData["Success"] = "Моторът е премахнат от количката.";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Cart/Checkout - формуляр за данни за доставка
        public async Task<IActionResult> Checkout()
        {
            var items = await cartService.GetItemsAsync(UserId);
            if (items.Count == 0)
                return RedirectToAction(nameof(Index));

            var model = new CheckoutViewModel { Items = items };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Items = await cartService.GetItemsAsync(UserId);
                return View(model);
            }

            var result = await orderService.CreateFromCartAsync(UserId, model.Order);
            if (!result.Success)
            {
                TempData["Error"] = result.Error;
                return RedirectToAction(nameof(Index));
            }

            TempData["Success"] = "Поръчка № " + result.Id + " е приета успешно! Ще се свържем с вас за потвърждение.";
            return RedirectToAction(nameof(Orders));
        }

        // GET: /Cart/Orders - моите поръчки
        public async Task<IActionResult> Orders()
        {
            var orders = await orderService.GetUserOrdersAsync(UserId);
            return View(orders);
        }
    }
}
