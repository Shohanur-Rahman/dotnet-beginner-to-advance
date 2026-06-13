using System.ComponentModel.DataAnnotations;

namespace JobFinder.Entities.Administration.DTOs.Request
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = default!;

        public bool IsRemember { get; set; }
    }
}
