using JobFinder.Entities.Administration.Models;

namespace JobFinder.Data.Repositories.Administration.Iterfaces
{
    public interface IUserRepository
    {
        #region Public Methods

        Task<bool> UserExistsAsync(string email);
        Task<IEnumerable<DbUser>> GetUsersAsync();
        Task<DbUser?> GetUserByEmailAsync(string email);
        Task<DbUser?> GetUserByIdAsync(int id);
        Task<DbUser> AddUserAsync(DbUser user);
        Task<DbUser> UpdateUserAsync(DbUser user);
        Task<bool> DeleteUserAsync(DbUser user);

        #endregion
    }
}
