using JobFinder.Entities.Administration.Models;
using Microsoft.EntityFrameworkCore;

namespace JobFinder.Data.DB
{
    public class DateBuilder
    {
        private ModelBuilder _modelBuilder;

        #region Constructor
        public DateBuilder(ModelBuilder modelBuilder)
        {
            _modelBuilder = modelBuilder;
        }
        #endregion

        #region Methods

        /// <summary>
        /// Initializes or configures the necessary role data for the current instance.
        /// </summary>
        public void Build()
        {
            this.SetupRoleData();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Configures the initial set of role data for the database model.
        /// </summary>
        /// <remarks>This method seeds predefined roles into the model builder for use during database
        /// initialization. It is intended to be called as part of the model configuration process and should not be
        /// invoked directly outside of database setup routines.</remarks>
        private void SetupRoleData()
        {
            this._modelBuilder.Entity<DbRole>().HasData(
                new DbRole
                {
                    Id = 1,
                    Name = "Employer",
                    Description = "This role only for job poster or employer"
                },
                new DbRole
                {
                    Id = 2,
                    Name = "JobSeeker",
                    Description = "This role only for job seekar"
                },
                new DbRole
                {
                    Id = 3,
                    Name = "SuperAdmin",
                    Description = "This role only for job seekar"
                },
                new DbRole
                {
                    Id = 4,
                    Name = "Admin",
                    Description = "This role only for job seekar"
                }
            );
        }

        #endregion
    }
}
