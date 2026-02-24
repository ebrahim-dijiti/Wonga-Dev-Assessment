using UserAuth.Application.DTOs;
using UserAuth.Application.Interfaces;
using UserAuth.Domain.Entities;
using BCrypt.Net;

namespace UserAuth.Application.Services
{
    /// <summary>
    /// Implements core authentication workflows: registration, login, and profile retrieval.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;

        public AuthService(IUserRepository userRepository, ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        /// <inheritdoc />
        public async Task<UserDetailsResponse?> RegisterAsync(RegisterRequest request)
        {
            // Prevent duplicate registrations.
            bool exists = await _userRepository.EmailExistsAsync(request.Email);
            if (exists)
            {
                return null;
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = request.Email.Trim().ToLowerInvariant(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);

            return MapToResponse(user);
        }

        /// <inheritdoc />
        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email.Trim().ToLowerInvariant());
            if (user == null)
            {
                return null;
            }

            bool passwordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);
            if (!passwordValid)
            {
                return null;
            }

            string token = _tokenService.GenerateToken(user.Id, user.Email);

            return new LoginResponse { Token = token };
        }

        /// <inheritdoc />
        public async Task<UserDetailsResponse?> GetUserDetailsAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
            {
                return null;
            }

            return MapToResponse(user);
        }

        /// <summary>
        /// Maps a User entity to its public-facing DTO.
        /// </summary>
        private static UserDetailsResponse MapToResponse(User user)
        {
            return new UserDetailsResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            };
        }
    }
}
