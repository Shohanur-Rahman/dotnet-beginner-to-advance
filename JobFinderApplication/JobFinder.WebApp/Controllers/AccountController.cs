using JobFinder.Business.Administration.Iterfaces;
using JobFinder.Common.Constants;
using JobFinder.Entities.Administration.DTOs.Request;
using JobFinder.WebApp.Utilities;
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
                DisplayMessageHelper.GetOrSetSuccessMessage(this, AppMessages.RegistrationSuccess, true);
                return RedirectToAction("Login", "Account");
            }
            catch (Exception ex)
            {
                DisplayMessageHelper.GetOrSetErrorMessage(this, ex.Message, true);
                _logger.LogError(ex, $"Error during registration {ex.Message}");
                throw;
            }
        }
    }
}
