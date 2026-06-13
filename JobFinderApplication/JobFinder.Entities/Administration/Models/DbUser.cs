

using Microsoft.EntityFrameworkCore;

namespace JobFinder.Entities.Administration.Models
{

    [Index(nameof(UserName), IsUnique = true)]
    [Index(nameof(Email), IsUnique = true)]
    public class DbUser : BaseClass
    {
        #region Properties

        /// <summary>
        /// Gets or sets the unique identifier for the entity.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the user role id.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Get or set the display name of the user. 
        /// This is the name that will be shown in the UI and can be different from the username. 
        /// It is optional and can be null if not provided.
        /// </summary>
        public string? DisplayName { get; set; }

        /// <summary>
        /// Gets or sets the user name associated with the account.
        /// </summary>
        public string UserName { get; set; } = default!;

        /// <summary>
        /// Gets or sets the email address associated with the user.
        /// </summary>
        public string Email { get; set; } = default!;

        /// <summary>
        /// Gets or sets the password associated with the account or resource.
        /// </summary>
        public string Password { get; set; } = default!;

        /// <summary>
        /// Gets or sets a value indicating whether the user's profile has been fully completed.
        /// </summary>
        public bool ProfileCompleted { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the object is locked.
        /// </summary>
        public bool IsLock { get; set; }
        #endregion

        #region Navigation Properties
        public DbRole Role { get; set; } = default!;
        #endregion
    }
}
