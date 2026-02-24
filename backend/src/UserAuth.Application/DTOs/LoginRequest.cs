using System.ComponentModel.DataAnnotations;

namespace UserAuth.Application.DTOs
{
    /// <summary>
    /// Data transfer object for login requests.
    /// </summary>
    public class LoginRequest
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "A valid email address is required.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        public string Password { get; set; } = string.Empty;
    }
}
