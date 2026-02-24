using UserAuth.Application.DTOs;

namespace UserAuth.Application.Interfaces
{
    /// <summary>
    /// Defines the contract for authentication-related business logic.
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Registers a new user account.
        /// Returns the created user's details on success, or null if the email is already taken.
        /// </summary>
        Task<UserDetailsResponse?> RegisterAsync(RegisterRequest request);

        /// <summary>
        /// Authenticates a user with email and password.
        /// Returns a JWT token on success, or null if the credentials are invalid.
        /// </summary>
        Task<LoginResponse?> LoginAsync(LoginRequest request);

        /// <summary>
        /// Retrieves profile information for the specified user.
        /// </summary>
        Task<UserDetailsResponse?> GetUserDetailsAsync(Guid userId);
    }
}
