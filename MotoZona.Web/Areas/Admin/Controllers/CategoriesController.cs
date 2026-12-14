using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MotoZona.Data;
using MotoZona.Data.Entities;
using MotoZona.Services.Interfaces;

namespace MotoZona.Web.Areas.Admin.Controllers
{
    // CRUD операции за категориите
    [Area("Admin")]
    [Authorize(Roles = DbSeeder.AdminRole)]
    public class CategoriesController : Controller
    {
        private readonly ICategoryService categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            this.categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await categoryService.GetAllAsync());
        }

        public IActionResult Create()
        {
            return View("Form", new Category());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            ModelState.Remove("Motorcycles");
            if (!ModelState.IsValid)
                return View("Form", category);

            await categoryService.CreateAsync(category);
            TempData["Success"] = "Категорията е добавена.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var category = await categoryService.GetByIdAsync(id);
            if (category == null)
                return NotFound();
            return View("Form", category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Category category)
        {
            ModelState.Remove("Motorcycles");
            if (!ModelState.IsValid)
                return View("Form", category);

            await categoryService.UpdateAsync(category);
            TempData["Success"] = "Промените са записани.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await categoryService.DeleteAsync(id);
            if (result.Success)
                TempData["Success"] = "Категорията е изтрита.";
            else
                TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
    }
}
