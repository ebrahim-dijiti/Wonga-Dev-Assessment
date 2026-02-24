namespace UserAuth.Application.DTOs
{
    /// <summary>
    /// Data transfer object returned after a successful login.
    /// Contains the JWT token for subsequent authenticated requests.
    /// </summary>
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
    }
}
