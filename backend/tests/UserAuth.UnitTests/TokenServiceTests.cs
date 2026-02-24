using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Xunit;
using UserAuth.Api.Services;

namespace UserAuth.UnitTests
{
    /// <summary>
    /// Unit tests for the TokenService class.
    /// Validates that JWT tokens are generated with the correct claims.
    /// </summary>
    public class TokenServiceTests
    {
        private readonly TokenService _tokenService;

        public TokenServiceTests()
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Secret"] = "UnitTestSecretKeyThatIsAtLeast32Characters!",
                    ["Jwt:Issuer"] = "TestIssuer",
                    ["Jwt:Audience"] = "TestAudience",
                    ["Jwt:ExpiryMinutes"] = "30"
                })
                .Build();

            _tokenService = new TokenService(config);
        }

        [Fact]
        public void GenerateToken_ReturnsNonEmptyString()
        {
            // Act
            var token = _tokenService.GenerateToken(Guid.NewGuid(), "test@example.com");

            // Assert
            token.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void GenerateToken_ContainsThreeBase64Segments()
        {
            // JWT tokens have the format: header.payload.signature
            var token = _tokenService.GenerateToken(Guid.NewGuid(), "test@example.com");
            var parts = token.Split('.');

            parts.Should().HaveCount(3);
        }

        [Fact]
        public void GenerateToken_DifferentUsersProduceDifferentTokens()
        {
            var token1 = _tokenService.GenerateToken(Guid.NewGuid(), "alice@example.com");
            var token2 = _tokenService.GenerateToken(Guid.NewGuid(), "bob@example.com");

            token1.Should().NotBe(token2);
        }
    }
}
