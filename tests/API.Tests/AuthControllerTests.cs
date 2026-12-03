using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using API.Tests.Models;

namespace API.Tests;

public class AuthControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }
    
    [Fact]
    public async Task Login_WithValidCredentials_ReturnsTokenWithUserRole()
    {
        using var loginResponse = await LoginAsync(CustomWebApplicationFactory.AdminUsername,
            CustomWebApplicationFactory.AdminPassword);
        
        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var body = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body.Token));

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(body.Token);
        Assert.Contains(jwt.Claims, c => c.Type == ClaimTypes.Role && c.Value == CustomWebApplicationFactory.AdminRole);
    }

    [Theory]
    [InlineData("adminuser")]
    [InlineData("ADMINUSER")]
    [InlineData("Adminuser")]
    public async Task Login_UsernameIsCaseInsensitive_ReturnsOk(string username)
    {
        using var loginResponse = await LoginAsync(username,
            CustomWebApplicationFactory.AdminPassword);

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);
    }

    [Theory]
    [InlineData(CustomWebApplicationFactory.AdminUsername, "wrongPassword")]
    [InlineData("unknownusername", "unknownpassword")]
    [InlineData(CustomWebApplicationFactory.OperatorUsername, CustomWebApplicationFactory.AdminPassword)]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized(string username, string password)
    {
        using var loginResponse = await LoginAsync(username, password);
        
        Assert.Equal(HttpStatusCode.Unauthorized, loginResponse.StatusCode);
    }

    [Fact]
    public async Task Login_TokenFromLogin_AuthorizesProtectedEndpoint()
    {
        var adminToken = await GetAdminTokenAsync();

        var incidentPayload = new
        {
            title = "Test Incident",
            description = "Test Description",
            severity = "Minor",
            networkElementId = 1
        };

        using var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/incidents");
        createRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        createRequest.Content = JsonContent.Create(incidentPayload);

        using var createResponse = await _client.SendAsync(createRequest);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
    }
    
    private Task<HttpResponseMessage> LoginAsync(string username, string password) =>
        _client.PostAsJsonAsync("/auth/login", new { username, password });

    private async Task<string> GetAdminTokenAsync()
    {
        using var response = await LoginAsync(
            CustomWebApplicationFactory.AdminUsername, CustomWebApplicationFactory.AdminPassword);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return body?.Token ?? throw new InvalidOperationException("Login response had no token");
    }
}