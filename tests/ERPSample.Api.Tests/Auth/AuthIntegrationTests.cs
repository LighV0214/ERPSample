using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ERPSample.Api.Tests.Infrastructure;
using ERPSample.Domain.Enums;
using Xunit;

namespace ERPSample.Api.Tests.Auth;

public sealed class AuthIntegrationTests : IClassFixture<ERPSampleApiFactory>
{
    private readonly HttpClient _client;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    public AuthIntegrationTests(ERPSampleApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_WithValidPayload_ReturnsTokenAndEmployeeRole()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            Email = $"employee-{Guid.NewGuid():N}@erpsample.local",
            Password = "Password123!"
        }, CancellationToken);

        response.EnsureSuccessStatusCode();

        var body = await ReadJsonAsync<AuthResponse>(response);

        Assert.NotEqual(Guid.Empty, body.UserId);
        Assert.Equal(UserRole.Employee.ToString(), body.Role);
        Assert.False(string.IsNullOrWhiteSpace(body.AccessToken));
        Assert.True(body.ExpiresAt > DateTimeOffset.UtcNow);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsToken()
    {
        var email = $"login-{Guid.NewGuid():N}@erpsample.local";
        await RegisterAsync(email, "Password123!");

        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            Email = email,
            Password = "Password123!"
        }, CancellationToken);

        response.EnsureSuccessStatusCode();

        var body = await ReadJsonAsync<AuthResponse>(response);

        Assert.Equal(email, body.Email);
        Assert.False(string.IsNullOrWhiteSpace(body.AccessToken));
    }

    [Fact]
    public async Task Me_WithoutToken_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/auth/me", CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Me_WithValidToken_ReturnsCurrentUser()
    {
        var email = $"me-{Guid.NewGuid():N}@erpsample.local";
        var auth = await RegisterAsync(email, "Password123!");

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        var response = await _client.SendAsync(request, CancellationToken);

        response.EnsureSuccessStatusCode();

        var body = await ReadJsonAsync<UserResponse>(response);

        Assert.Equal(auth.UserId, body.Id);
        Assert.Equal(email, body.Email);
        Assert.Equal(UserRole.Employee.ToString(), body.Role);
    }

    [Fact]
    public async Task AssignUserRole_WithEmployeeToken_ReturnsForbidden()
    {
        var auth = await RegisterAsync($"forbidden-{Guid.NewGuid():N}@erpsample.local", "Password123!");

        using var request = new HttpRequestMessage(HttpMethod.Put, $"/api/auth/users/{auth.UserId}/role")
        {
            Content = JsonContent.Create(new
            {
                Role = UserRole.HrManager
            })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);

        var response = await _client.SendAsync(request, CancellationToken);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AssignUserRole_WithAdminToken_UpdatesUserRole()
    {
        var employee = await RegisterAsync($"role-{Guid.NewGuid():N}@erpsample.local", "Password123!");
        var admin = await LoginAsync("admin@dev.local", "Admin@123");

        using var request = new HttpRequestMessage(HttpMethod.Put, $"/api/auth/users/{employee.UserId}/role")
        {
            Content = JsonContent.Create(new
            {
                Role = UserRole.HrManager
            })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", admin.AccessToken);

        var response = await _client.SendAsync(request, CancellationToken);

        response.EnsureSuccessStatusCode();

        var body = await ReadJsonAsync<UserResponse>(response);

        Assert.Equal(employee.UserId, body.Id);
        Assert.Equal(UserRole.HrManager.ToString(), body.Role);
    }

    private async Task<AuthResponse> RegisterAsync(string email, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            Email = email,
            Password = password
        }, CancellationToken);

        response.EnsureSuccessStatusCode();

        return await ReadJsonAsync<AuthResponse>(response);
    }

    private async Task<AuthResponse> LoginAsync(string email, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            Email = email,
            Password = password
        }, CancellationToken);

        response.EnsureSuccessStatusCode();

        return await ReadJsonAsync<AuthResponse>(response);
    }

    private static async Task<T> ReadJsonAsync<T>(HttpResponseMessage response)
    {
        await using var stream = await response.Content.ReadAsStreamAsync(CancellationToken);
        var body = await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions, CancellationToken);

        return body ?? throw new InvalidOperationException($"Response body could not be deserialized as {typeof(T).Name}.");
    }

    private sealed record AuthResponse(
        Guid UserId,
        string Email,
        string Role,
        string AccessToken,
        DateTimeOffset ExpiresAt);

    private sealed record UserResponse(
        Guid Id,
        string Email,
        string Role,
        DateTime CreatedAt);
}
