using JobFinder.Data.DB;
using JobFinder.Data.Repositories.Administration.Iterfaces;
using JobFinder.Entities.Administration.Models;
using Microsoft.EntityFrameworkCore;

namespace JobFinder.Data.Repositories.Administration.Implementations
{
    public class UserRepository: IUserRepository
    {
        #region Fields

        private readonly JobFinderDbContext _context;
        #endregion

        #region Constructors
        public UserRepository(JobFinderDbContext dbContext)
        {
            _context = dbContext;
        }
        #endregion

        #region Public Methods

        public async Task<bool> UserExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<DbUser>> GetUsersAsync()
        {
            return await _context.Users.ToListAsync();

        }

        public async Task<DbUser?> GetUserByEmailAsync(string email)
        {
            return await _context.Users.Where(u => u.Email == email).Include(u => u.Role).FirstOrDefaultAsync();
        }

        public async Task<DbUser?> GetUserByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        } 

        public async Task<DbUser> AddUserAsync(DbUser user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<DbUser> UpdateUserAsync(DbUser user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteUserAsync(DbUser user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return true;
        }
        #endregion
    }
}
