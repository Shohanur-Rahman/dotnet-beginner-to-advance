using AutoMapper;
using JobFinder.Business.Administration.Iterfaces;
using JobFinder.Common.Constants;
using JobFinder.Data.Repositories.Administration.Iterfaces;
using JobFinder.Entities.Administration.DTOs.Request;
using JobFinder.Entities.Administration.DTOs.Response;
using JobFinder.Entities.Administration.Models;

namespace JobFinder.Business.Administration.Implementations
{
    public class AuthService: IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public AuthService(IUserRepository userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<RegisterResponse> RegisterUserAsync(RegisterViewModel model)
        {
            if(model == null)
                throw new ArgumentNullException("model");

            // Check if user with the same email already exists
            var existingUser = await _userRepository.UserExistsAsync(model.Email);

            if (existingUser)
                throw new InvalidOperationException(AppMessages.EmailExists);

            // Create a new user entity
            var user = _mapper.Map<DbUser>(model);

            // Save the user to the database
            var result = await _userRepository.AddUserAsync(user);
            return _mapper.Map<RegisterResponse>(result);
        }

        public async Task<RegisterResponse> LoginUserAsync(LoginRequest model)
        {
            var user = await _userRepository.GetUserByEmailAsync(model.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
                throw new InvalidOperationException(AppMessages.LoginFailed);

            return _mapper.Map<RegisterResponse>(user);

        }
}
}
