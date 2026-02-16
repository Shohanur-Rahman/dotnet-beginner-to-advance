using System.ComponentModel.DataAnnotations;

namespace JobFinder.Entities.Administration.DTOs.Request
{
    public class RegisterViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the user role id.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Gets or sets the email address associated with the user.
        /// </summary>
        [EmailAddress(ErrorMessage = "Invalid email address format.")]
        public required string Email { get; set; } = default!;

        /// <summary>
        /// Gets or sets the password associated with the account or resource.
        /// </summary>
        /// 
        [Required(ErrorMessage = "Password is required.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&]).{8,}$",
        ErrorMessage = "Password must be at least 8 characters long, contain at least one uppercase letter, one lowercase letter, one number, and one special character.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = default!;

        /// <summary>
        /// Gets or sets the confirmation password entered by the user.
        /// </summary>
        /// <remarks>This property is typically used to verify that the user has entered their intended
        /// password correctly by requiring the same value as the primary password field.</remarks>
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = default!;

        public bool IsAgreed { get; set; }
        #endregion
    }
}
