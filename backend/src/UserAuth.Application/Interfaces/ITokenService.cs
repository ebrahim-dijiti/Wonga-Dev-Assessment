namespace UserAuth.Application.Interfaces
{
    /// <summary>
    /// Abstracts JWT token generation so it can be tested independently.
    /// </summary>
    public interface ITokenService
    {
        /// <summary>
        /// Generates a signed JWT containing the user's identifier and email as claims.
        /// </summary>
        string GenerateToken(Guid userId, string email);
    }
}
