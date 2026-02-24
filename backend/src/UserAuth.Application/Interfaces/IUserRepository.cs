using UserAuth.Domain.Entities;

namespace UserAuth.Application.Interfaces
{
    /// <summary>
    /// Abstracts data access for User entities.
    /// </summary>
    public interface IUserRepository
    {
        /// <summary>
        /// Retrieves a user by their unique identifier.
        /// </summary>
        Task<User?> GetByIdAsync(Guid id);

        /// <summary>
        /// Retrieves a user by their email address.
        /// </summary>
        Task<User?> GetByEmailAsync(string email);

        /// <summary>
        /// Persists a new user record to the data store.
        /// </summary>
        Task AddAsync(User user);

        /// <summary>
        /// Checks whether a user with the given email already exists.
        /// </summary>
        Task<bool> EmailExistsAsync(string email);
    }
}
