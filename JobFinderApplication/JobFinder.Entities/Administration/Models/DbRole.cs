using Microsoft.EntityFrameworkCore;

namespace JobFinder.Entities.Administration.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class DbRole
    {
        #region Properties

        /// <summary>
        /// Gets or sets the unique identifier for the entity.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name associated with the object.
        /// </summary>
        public string Name { get; set; } = default!;

        /// <summary>
        /// Gets or sets the description associated with this instance.
        /// </summary>
        public string? Description { get; set; }
        #endregion
    }
}
