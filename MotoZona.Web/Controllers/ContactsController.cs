using Microsoft.AspNetCore.Mvc;
using MotoZona.Services.Interfaces;
using MotoZona.Web.ViewModels;

namespace MotoZona.Web.Controllers
{
    // Страница "Контакти и сервиз"
    public class ContactsController : Controller
    {
        private readonly IPageService pageService;
        private readonly IServiceRequestService requestService;

        public ContactsController(IPageService pageService, IServiceRequestService requestService)
        {
            this.pageService = pageService;
            this.requestService = requestService;
        }

        public async Task<IActionResult> Index()
        {
            var model = new ContactsViewModel
            {
                Contacts = await pageService.GetByKeyAsync("contacts"),
                Service = await pageService.GetByKeyAsync("service")
            };
            return View(model);
        }

        // POST: изпращане на заявка за сервиз
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Contacts = await pageService.GetByKeyAsync("contacts");
                model.Service = await pageService.GetByKeyAsync("service");
                return View(model);
            }

            await requestService.CreateAsync(model.Request);
            TempData["Success"] = "Благодарим ви! Заявката е изпратена. Ще се свържем с вас до 24 часа.";
            return RedirectToAction(nameof(Index));
        }
    }
}
