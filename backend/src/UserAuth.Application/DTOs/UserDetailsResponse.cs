namespace UserAuth.Application.DTOs
{
    /// <summary>
    /// Data transfer object that exposes user profile information.
    /// Excludes sensitive fields such as the password hash.
    /// </summary>
    public class UserDetailsResponse
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
