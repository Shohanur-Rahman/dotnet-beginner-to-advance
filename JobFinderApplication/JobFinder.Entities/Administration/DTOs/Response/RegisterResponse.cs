namespace JobFinder.Entities.Administration.DTOs.Response
{
    public class RegisterResponse
    {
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
        /// Gets or sets the role of the user.
        /// </summary>
        public string Role { get; set; } = default!;
    }
}
