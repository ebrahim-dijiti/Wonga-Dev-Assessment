using System;
using System.ComponentModel.DataAnnotations;

namespace UserAuth.Domain.Entities
{
    /// <summary>
    /// Represents a registered user in the system.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Unique identifier for the user record.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// User's first name.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// User's last name.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// User's email address. Must be unique across the system.
        /// </summary>
        [Required]
        [MaxLength(256)]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Hashed password. Raw passwords are never stored.
        /// </summary>
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// Timestamp indicating when the user was created (UTC).
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
