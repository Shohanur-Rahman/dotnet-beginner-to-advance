using JobFinder.Business.Administration.Iterfaces;
using JobFinder.Entities.Administration.DTOs.Request;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace JobFinder.WebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly ILogger<AccountController> _logger;
        private readonly IAuthService _authService;
        public AccountController(ILogger<AccountController> logger, IAuthService authService)
        {
            _logger = logger;
            _authService = authService;
        }
        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if(!ModelState.IsValid)
                return View(model);

            try
            {
                var result = await _authService.RegisterUserAsync(model);

                if(result?.Id > 0)
                {
                    //TempData["SuccessMessage"] = "Registration successful! Please log in.";
                    return RedirectToAction("Login", "Account");
                }
                else
                {
                    //TempData["ErrorMessage"] = "Registration failed. Please try again.";
                    return View(model);
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }
}
