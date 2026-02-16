using JobFinder.Entities.Administration.DTOs.Request;
using JobFinder.Entities.Administration.DTOs.Response;

namespace JobFinder.Business.Administration.Iterfaces
{
    public interface IAuthService
    {
        Task<RegisterResponse> RegisterUserAsync(RegisterViewModel model);
    }
}
