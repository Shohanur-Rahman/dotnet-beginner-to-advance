using JobFinder.Business.Administration.Iterfaces;
using JobFinder.Common.Constants;
using JobFinder.Common.Services.Interfaces;
using JobFinder.Entities.Administration.DTOs.Request;
using JobFinder.WebApp.Utilities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var result = await _authService.LoginUserAsync(model);
                string roleName= string.Empty;
                if (result is not null)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, result.Id.ToString()),
                        new Claim(ClaimTypes.Email, result.Email),
                        new Claim(ClaimTypes.Name, result.UserName)
                    };

                    if(result.Role is not null)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, result.Role));
                        roleName = result.Role;
                    }

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = model.IsRemember,
                        ExpiresUtc = model.IsRemember?DateTimeOffset.UtcNow.AddDays(30): DateTimeOffset.UtcNow.AddDays(1)
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme, 
                        new ClaimsPrincipal(claimsIdentity), authProperties);
                }
                DisplayMessageHelper.GetOrSetSuccessMessage(this, AppMessages.LoginSuccess, true);

                if (roleName.Contains("Admin", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index", "AdminDashboard");
                }
                else if (roleName.Contains("Employer", StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index", "EmployerDashboard");
                }
                else
                {
                    return RedirectToAction("Index", "JobSeekerDashboard");
                }
            }
            catch (InvalidOperationException ex)
            {
                DisplayMessageHelper.GetOrSetErrorMessage(this, AppMessages.LoginFailed, true);
                _logger.LogError(ex, $"Error during login {ex.Message}");
                return View(model);
            }
            catch (Exception ex)
            {
                DisplayMessageHelper.GetOrSetErrorMessage(this, AppMessages.DefaultErrorMessage, true);
                _logger.LogError(ex, $"Error during login {ex.Message}");
                throw;
            }
        }
    }
}
