using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MotoZona.Data;
using MotoZona.Data.Entities;
using MotoZona.Services.Interfaces;

namespace MotoZona.Web.Areas.Admin.Controllers
{
    // CRUD операции за марките
    [Area("Admin")]
    [Authorize(Roles = DbSeeder.AdminRole)]
    public class BrandsController : Controller
    {
        private readonly IBrandService brandService;

        public BrandsController(IBrandService brandService)
        {
            this.brandService = brandService;
        }

        public async Task<IActionResult> Index()
        {
            return View(await brandService.GetAllWithMotorcyclesAsync());
        }

        public IActionResult Create()
        {
            return View("Form", new Brand());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Brand brand)
        {
            ModelState.Remove("Motorcycles");
            if (!ModelState.IsValid)
                return View("Form", brand);

            await brandService.CreateAsync(brand);
            TempData["Success"] = "Марката е добавена.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var brand = await brandService.GetByIdAsync(id);
            if (brand == null)
                return NotFound();
            return View("Form", brand);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Brand brand)
        {
            ModelState.Remove("Motorcycles");
            if (!ModelState.IsValid)
                return View("Form", brand);

            await brandService.UpdateAsync(brand);
            TempData["Success"] = "Промените са записани.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await brandService.DeleteAsync(id);
            if (result.Success)
                TempData["Success"] = "Марката е изтрита.";
            else
                TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
    }
}
