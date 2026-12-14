using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MotoZona.Data;
using MotoZona.Data.Entities;
using MotoZona.Services.Interfaces;
using MotoZona.Services.Models;
using MotoZona.Web.Helpers;

namespace MotoZona.Web.Areas.Admin.Controllers
{
    // CRUD операции за моторите (артикулите)
    [Area("Admin")]
    [Authorize(Roles = DbSeeder.AdminRole)]
    public class MotorcyclesController : Controller
    {
        private readonly IMotorcycleService motorcycleService;
        private readonly ICategoryService categoryService;
        private readonly IBrandService brandService;
        private readonly IWebHostEnvironment env;

        public MotorcyclesController(IMotorcycleService motorcycleService, ICategoryService categoryService,
            IBrandService brandService, IWebHostEnvironment env)
        {
            this.motorcycleService = motorcycleService;
            this.categoryService = categoryService;
            this.brandService = brandService;
            this.env = env;
        }

        public async Task<IActionResult> Index(string? search)
        {
            ViewBag.Search = search;
            var list = await motorcycleService.SearchAsync(new MotorcycleFilter { Search = search });
            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            await FillDropDowns();
            return View("Form", new Motorcycle { IsNew = true, Year = DateTime.Now.Year, Quantity = 1 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Motorcycle motorcycle, IFormFile? imageFile)
        {
            await CheckImage(imageFile);
            if (!ModelState.IsValid)
            {
                await FillDropDowns();
                return View("Form", motorcycle);
            }

            if (imageFile != null)
                motorcycle.ImageUrl = await ImageHelper.SaveAsync(imageFile, env, "motors");

            await motorcycleService.CreateAsync(motorcycle);
            TempData["Success"] = "Моторът е добавен успешно.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var motorcycle = await motorcycleService.GetByIdAsync(id);
            if (motorcycle == null)
                return NotFound();

            await FillDropDowns();
            return View("Form", motorcycle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Motorcycle motorcycle, IFormFile? imageFile)
        {
            await CheckImage(imageFile);
            if (!ModelState.IsValid)
            {
                await FillDropDowns();
                return View("Form", motorcycle);
            }

            // Ако е качена нова снимка - заменяме старата
            if (imageFile != null)
                motorcycle.ImageUrl = await ImageHelper.SaveAsync(imageFile, env, "motors");

            // Навигационните свойства не трябва да се обновяват
            motorcycle.Brand = null;
            motorcycle.Category = null;

            await motorcycleService.UpdateAsync(motorcycle);
            TempData["Success"] = "Промените са записани.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await motorcycleService.DeleteAsync(id);
            if (result.Success)
                TempData["Success"] = "Моторът е изтрит.";
            else
                TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index));
        }

        private async Task FillDropDowns()
        {
            ViewBag.Brands = new SelectList(await brandService.GetAllAsync(), "Id", "Name");
            ViewBag.Categories = new SelectList(await categoryService.GetAllAsync(), "Id", "Name");
        }

        private Task CheckImage(IFormFile? imageFile)
        {
            if (imageFile != null && !ImageHelper.IsValid(imageFile))
                ModelState.AddModelError("ImageUrl", "Позволени са само снимки (jpg, png, webp) до 5 MB.");
            return Task.CompletedTask;
        }
    }
}
