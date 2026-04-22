using JobFinder.Business.Administration.Iterfaces;
using JobFinder.Common.Constants;
using JobFinder.Common.Services.Interfaces;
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
        private readonly IEmailService _emailService;
        public AccountController(ILogger<AccountController> logger, IAuthService authService, IEmailService emailService)
        {
            _logger = logger;
            _authService = authService;
            _emailService = emailService;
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
                
                if(result is not null)
                {
                    var templlatePath = Path.Combine(Directory.GetCurrentDirectory(), "EmailTemplates", "UserRegistrationEmailTemplate.html");
                    var emailBody = await System.IO.File.ReadAllTextAsync(templlatePath);

                    emailBody = emailBody.Replace("{{username}}", result.Email)
                        .Replace("{{verification_link}}", "http://localhost:5039/Account/VerifyEmail?token=someToken");

                    await _emailService.SendEmailAsync(model.Email, 
                        "Welcome to JobFinder", 
                        emailBody);
                }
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
