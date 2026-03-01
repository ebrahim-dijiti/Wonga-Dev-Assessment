using UserAuth.Application.DTOs;

namespace UserAuth.Application.Interfaces
{
    public interface IAuthService
    {
        Task<UserDetailsResponse?> RegisterAsync(RegisterRequest request);
        Task<LoginResponse?> LoginAsync(LoginRequest request);
        Task<UserDetailsResponse?> GetUserDetailsAsync(Guid userId);
    }
}
