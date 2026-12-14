using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MotoZona.Data;
using MotoZona.Web.ViewModels;

namespace MotoZona.Web.Controllers
{
    // Вход, регистрация и изход на потребители
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly SignInManager<IdentityUser> signInManager;

        public AccountController(UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await signInManager.PasswordSignInAsync(model.Email, model.Password,
                model.RememberMe, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Грешен имейл или парола.");
                return View(model);
            }

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                return Redirect(model.ReturnUrl);

            // Администраторът отива директно в админ панела
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user != null && await userManager.IsInRoleAsync(user, DbSeeder.AdminRole))
                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = new IdentityUser { UserName = model.Email, Email = model.Email };
            var result = await userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    if (error.Code == "DuplicateUserName" || error.Code == "DuplicateEmail")
                        ModelState.AddModelError("", "Вече има регистрация с този имейл.");
                    else
                        ModelState.AddModelError("", "Паролата трябва да съдържа поне 6 символа и поне една цифра.");
                }
                return View(model);
            }

            // Всеки нов потребител е клиент
            await userManager.AddToRoleAsync(user, DbSeeder.ClientRole);
            await signInManager.SignInAsync(user, isPersistent: false);

            TempData["Success"] = "Регистрацията е успешна! Добре дошли в МотоЗона.";
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
