using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MotoZona.Data;
using MotoZona.Data.Entities;
using MotoZona.Services.Interfaces;

namespace MotoZona.Web.Areas.Admin.Controllers
{
    // Промяна на текстовете на страниците (Начало, Контакти, Сервиз)
    [Area("Admin")]
    [Authorize(Roles = DbSeeder.AdminRole)]
    public class PagesController : Controller
    {
        private readonly IPageService pageService;

        public PagesController(IPageService pageService)
        {
            this.pageService = pageService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await pageService.GetAllAsync());
        }

        public async Task<IActionResult> Edit(int id)
        {
            var page = await pageService.GetByIdAsync(id);
            if (page == null)
                return NotFound();
            return View(page);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PageContent page)
        {
            ModelState.Remove("Key");
            if (!ModelState.IsValid)
                return View(page);

            await pageService.UpdateAsync(page.Id, page.Title, page.Content);
            TempData["Success"] = "Страницата е обновена.";
            return RedirectToAction(nameof(Index));
        }
    }
}
