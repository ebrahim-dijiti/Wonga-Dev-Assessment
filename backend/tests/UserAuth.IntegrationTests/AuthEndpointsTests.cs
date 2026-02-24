using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Xunit;
using UserAuth.Application.DTOs;

namespace UserAuth.IntegrationTests
{
    /// <summary>
    /// End-to-end integration tests that exercise the full HTTP pipeline.
    /// Tests cover registration, login, and authenticated user details retrieval.
    /// </summary>
    public class AuthEndpointsTests : IClassFixture<CustomWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly JsonSerializerOptions _jsonOptions;

        public AuthEndpointsTests(CustomWebApplicationFactory factory)
        {
            _client = factory.CreateClient();
            _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        // ---------------------------------------------------------------
        //  Registration
        // ---------------------------------------------------------------

        [Fact]
        public async Task Register_WithValidData_Returns201()
        {
            var request = new RegisterRequest
            {
                FirstName = "Alice",
                LastName = "Smith",
                Email = "alice.register@test.com",
                Password = "StrongPass123"
            };

            var response = await _client.PostAsJsonAsync("/api/auth/register", request);

            response.StatusCode.Should().Be(HttpStatusCode.Created);

            var body = await response.Content.ReadFromJsonAsync<UserDetailsResponse>(_jsonOptions);
            body.Should().NotBeNull();
            body!.FirstName.Should().Be("Alice");
            body.Email.Should().Be("alice.register@test.com");
        }

        [Fact]
        public async Task Register_WithDuplicateEmail_Returns409()
        {
            var request = new RegisterRequest
            {
                FirstName = "Bob",
                LastName = "Jones",
                Email = "bob.dup@test.com",
                Password = "StrongPass123"
            };

            // First registration should succeed.
            await _client.PostAsJsonAsync("/api/auth/register", request);

            // Second registration with the same email should fail.
            var response = await _client.PostAsJsonAsync("/api/auth/register", request);
            response.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task Register_WithMissingFields_Returns400()
        {
            var request = new { Email = "incomplete@test.com" };

            var response = await _client.PostAsJsonAsync("/api/auth/register", request);
            response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        }

        // ---------------------------------------------------------------
        //  Login
        // ---------------------------------------------------------------

        [Fact]
        public async Task Login_WithValidCredentials_ReturnsToken()
        {
            // Register first.
            var register = new RegisterRequest
            {
                FirstName = "Carol",
                LastName = "White",
                Email = "carol.login@test.com",
                Password = "StrongPass123"
            };
            await _client.PostAsJsonAsync("/api/auth/register", register);

            // Login.
            var login = new LoginRequest
            {
                Email = "carol.login@test.com",
                Password = "StrongPass123"
            };
            var response = await _client.PostAsJsonAsync("/api/auth/login", login);

            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var body = await response.Content.ReadFromJsonAsync<LoginResponse>(_jsonOptions);
            body.Should().NotBeNull();
            body!.Token.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public async Task Login_WithWrongPassword_Returns401()
        {
            var register = new RegisterRequest
            {
                FirstName = "Dave",
                LastName = "Black",
                Email = "dave.wrongpw@test.com",
                Password = "CorrectPassword"
            };
            await _client.PostAsJsonAsync("/api/auth/register", register);

            var login = new LoginRequest
            {
                Email = "dave.wrongpw@test.com",
                Password = "WrongPassword"
            };
            var response = await _client.PostAsJsonAsync("/api/auth/login", login);

            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        // ---------------------------------------------------------------
        //  Authenticated user details
        // ---------------------------------------------------------------

        [Fact]
        public async Task GetUserDetails_WithoutToken_Returns401()
        {
            var response = await _client.GetAsync("/api/auth/me");
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task GetUserDetails_WithValidToken_ReturnsProfile()
        {
            // Register.
            var register = new RegisterRequest
            {
                FirstName = "Eve",
                LastName = "Green",
                Email = "eve.profile@test.com",
                Password = "StrongPass123"
            };
            await _client.PostAsJsonAsync("/api/auth/register", register);

            // Login to get a token.
            var login = new LoginRequest
            {
                Email = "eve.profile@test.com",
                Password = "StrongPass123"
            };
            var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", login);
            var loginBody = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>(_jsonOptions);

            // Fetch profile with the token.
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", loginBody!.Token);

            var response = await _client.SendAsync(request);
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var profile = await response.Content.ReadFromJsonAsync<UserDetailsResponse>(_jsonOptions);
            profile.Should().NotBeNull();
            profile!.FirstName.Should().Be("Eve");
            profile.LastName.Should().Be("Green");
            profile.Email.Should().Be("eve.profile@test.com");
        }
    }
}
