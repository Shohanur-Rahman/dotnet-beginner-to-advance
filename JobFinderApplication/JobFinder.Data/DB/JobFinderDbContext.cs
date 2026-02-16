using JobFinder.Entities.Administration.Models;
using JobFinder.Entities.Todos.Models;
using Microsoft.EntityFrameworkCore;

namespace JobFinder.Data.DB
{
    public class JobFinderDbContext : DbContext
    {
        #region Constructor
        public JobFinderDbContext(DbContextOptions<JobFinderDbContext> options) : base(options)
        {
        }
        #endregion

        #region Configurations

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            new DateBuilder(modelBuilder).Build();
        }

        #endregion


        #region DbSets

        public DbSet<DbTodoItem> TodoItems { get; set; } = null!;
        public DbSet<DbRole> Roles { get; set; } = null!;
        public DbSet<DbUser> Users { get; set; } = null!;

        #endregion
    }
}
