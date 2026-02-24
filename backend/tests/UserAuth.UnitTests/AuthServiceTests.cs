using Moq;
using FluentAssertions;
using Xunit;
using UserAuth.Application.DTOs;
using UserAuth.Application.Interfaces;
using UserAuth.Application.Services;
using UserAuth.Domain.Entities;

namespace UserAuth.UnitTests
{
    /// <summary>
    /// Unit tests for the AuthService class.
    /// Verifies registration, login, and profile retrieval logic in isolation
    /// by mocking the repository and token service dependencies.
    /// </summary>
    public class AuthServiceTests
    {
        private readonly Mock<IUserRepository> _userRepoMock;
        private readonly Mock<ITokenService> _tokenServiceMock;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _userRepoMock = new Mock<IUserRepository>();
            _tokenServiceMock = new Mock<ITokenService>();
            _authService = new AuthService(_userRepoMock.Object, _tokenServiceMock.Object);
        }

        // ---------------------------------------------------------------
        //  Registration tests
        // ---------------------------------------------------------------

        [Fact]
        public async Task RegisterAsync_WithNewEmail_ReturnsUserDetails()
        {
            // Arrange
            _userRepoMock.Setup(r => r.EmailExistsAsync(It.IsAny<string>()))
                .ReturnsAsync(false);

            var request = new RegisterRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                Password = "SecurePassword123"
            };

            // Act
            var result = await _authService.RegisterAsync(request);

            // Assert
            result.Should().NotBeNull();
            result!.FirstName.Should().Be("John");
            result.LastName.Should().Be("Doe");
            result.Email.Should().Be("john@example.com");
            _userRepoMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once);
        }

        [Fact]
        public async Task RegisterAsync_WithExistingEmail_ReturnsNull()
        {
            // Arrange
            _userRepoMock.Setup(r => r.EmailExistsAsync("john@example.com"))
                .ReturnsAsync(true);

            var request = new RegisterRequest
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                Password = "SecurePassword123"
            };

            // Act
            var result = await _authService.RegisterAsync(request);

            // Assert
            result.Should().BeNull();
            _userRepoMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task RegisterAsync_TrimsAndLowercasesEmail()
        {
            // Arrange
            _userRepoMock.Setup(r => r.EmailExistsAsync(It.IsAny<string>()))
                .ReturnsAsync(false);

            var request = new RegisterRequest
            {
                FirstName = "  Jane  ",
                LastName = "  Doe  ",
                Email = "  Jane@Example.COM  ",
                Password = "SecurePassword123"
            };

            User? savedUser = null;
            _userRepoMock.Setup(r => r.AddAsync(It.IsAny<User>()))
                .Callback<User>(u => savedUser = u)
                .Returns(Task.CompletedTask);

            // Act
            await _authService.RegisterAsync(request);

            // Assert
            savedUser.Should().NotBeNull();
            savedUser!.Email.Should().Be("jane@example.com");
            savedUser.FirstName.Should().Be("Jane");
            savedUser.LastName.Should().Be("Doe");
        }

        // ---------------------------------------------------------------
        //  Login tests
        // ---------------------------------------------------------------

        [Fact]
        public async Task LoginAsync_WithValidCredentials_ReturnsToken()
        {
            // Arrange
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword("SecurePassword123");
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "john@example.com",
                PasswordHash = hashedPassword
            };

            _userRepoMock.Setup(r => r.GetByEmailAsync("john@example.com"))
                .ReturnsAsync(user);

            _tokenServiceMock.Setup(t => t.GenerateToken(user.Id, user.Email))
                .Returns("mock-jwt-token");

            var request = new LoginRequest
            {
                Email = "john@example.com",
                Password = "SecurePassword123"
            };

            // Act
            var result = await _authService.LoginAsync(request);

            // Assert
            result.Should().NotBeNull();
            result!.Token.Should().Be("mock-jwt-token");
        }

        [Fact]
        public async Task LoginAsync_WithWrongPassword_ReturnsNull()
        {
            // Arrange
            string hashedPassword = BCrypt.Net.BCrypt.HashPassword("CorrectPassword");
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "john@example.com",
                PasswordHash = hashedPassword
            };

            _userRepoMock.Setup(r => r.GetByEmailAsync("john@example.com"))
                .ReturnsAsync(user);

            var request = new LoginRequest
            {
                Email = "john@example.com",
                Password = "WrongPassword"
            };

            // Act
            var result = await _authService.LoginAsync(request);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public async Task LoginAsync_WithNonexistentEmail_ReturnsNull()
        {
            // Arrange
            _userRepoMock.Setup(r => r.GetByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((User?)null);

            var request = new LoginRequest
            {
                Email = "nobody@example.com",
                Password = "Whatever123"
            };

            // Act
            var result = await _authService.LoginAsync(request);

            // Assert
            result.Should().BeNull();
        }

        // ---------------------------------------------------------------
        //  User details tests
        // ---------------------------------------------------------------

        [Fact]
        public async Task GetUserDetailsAsync_WithExistingUser_ReturnsDetails()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                Id = userId,
                FirstName = "John",
                LastName = "Doe",
                Email = "john@example.com",
                CreatedAt = DateTime.UtcNow
            };

            _userRepoMock.Setup(r => r.GetByIdAsync(userId))
                .ReturnsAsync(user);

            // Act
            var result = await _authService.GetUserDetailsAsync(userId);

            // Assert
            result.Should().NotBeNull();
            result!.Id.Should().Be(userId);
            result.FirstName.Should().Be("John");
            result.LastName.Should().Be("Doe");
            result.Email.Should().Be("john@example.com");
        }

        [Fact]
        public async Task GetUserDetailsAsync_WithUnknownId_ReturnsNull()
        {
            // Arrange
            _userRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((User?)null);

            // Act
            var result = await _authService.GetUserDetailsAsync(Guid.NewGuid());

            // Assert
            result.Should().BeNull();
        }
    }
}
