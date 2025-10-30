using EventApp.Domain.Entity;
using EventApp.Domain.Interfaces;
using EventApp.Domain.Interfaces.Repos;
using EventApp.Application.Interfaces.Service;
using Microsoft.AspNetCore.Identity;

namespace EventApp.Application.Service
{
    public class AuthService: IAuthService
    {
        private readonly IJwtProvider _jwtProvider;
        private readonly IUserRepository _userRepository;

        public AuthService(IJwtProvider jwtProvider, IUserRepository userRepository)
        {
            _jwtProvider = jwtProvider;
            _userRepository = userRepository;
        }

        public async Task<string?> LoginAsync(string name, string password)
        {
            var user = await _userRepository.GetByUserNameAsync(name);

            if (user == null)
                throw new ArgumentNullException("User not found");

            var verifyResult = new PasswordHasher<User>()
                .VerifyHashedPassword(user, user.PasswordHash, password);

            if (verifyResult == PasswordVerificationResult.Success)
            {
                return _jwtProvider.Generate(user);
            }
            else
            {
                throw new UnauthorizedAccessException("Invalid password");
            }
        }

        public async Task RegisterAsync(string name, string email, string password)
        {
            var user = User.Create(
                name, 
                email, 
                new PasswordHasher<User>()
                    .HashPassword(null!, password)
            );

            await _userRepository.CreateAsync(user);
        }
    }
}
