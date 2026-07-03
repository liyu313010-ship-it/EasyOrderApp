using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using EasyOrderBackend.Data;
using EasyOrderBackend.Models;
using Microsoft.Extensions.DependencyInjection;

namespace EasyOrderBackend.Tests;

public class ApiSecurityAndOrderTests : IClassFixture<EasyOrderFactory>
{
    private readonly EasyOrderFactory _factory;
    private readonly HttpClient _client;

    public ApiSecurityAndOrderTests(EasyOrderFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task DisabledUserCannotLogin()
    {
        var username = $"disabled_{Guid.NewGuid():N}";
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<EasyOrderDbContext>();
            db.Users.Add(new User
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("StrongPass123!"),
                IsActive = false
            });
            await db.SaveChangesAsync();
        }

        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            username,
            password = "StrongPass123!"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task RegularUserCannotReadAdminOrders()
    {
        var token = await RegisterAndGetTokenAsync();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/orders");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task CreateOrderWithSameRequestIdIsIdempotent()
    {
        var token = await RegisterAndGetTokenAsync();
        var menuItemId = GetMenuItemId();
        var requestId = $"test-{Guid.NewGuid():N}";
        var payload = new
        {
            clientRequestId = requestId,
            orderItems = new[] { new { menuItemId, quantity = 1, remark = "", spiceLevel = "" } },
            remark = "",
            tableNumber = $"T-{Guid.NewGuid():N}"[..12],
            peopleCount = 1,
            orderType = "DineIn"
        };

        var first = await PostAuthorizedAsync("/api/orders", payload, token);
        var second = await PostAuthorizedAsync("/api/orders", payload, token);

        Assert.Equal(GetDataId(first), GetDataId(second));
    }

    [Fact]
    public async Task UserCannotReadAnotherUsersOrder()
    {
        var ownerToken = await RegisterAndGetTokenAsync();
        var otherToken = await RegisterAndGetTokenAsync();
        var payload = new
        {
            clientRequestId = $"test-{Guid.NewGuid():N}",
            orderItems = new[] { new { menuItemId = GetMenuItemId(), quantity = 1, remark = "", spiceLevel = "" } },
            remark = "",
            tableNumber = $"T-{Guid.NewGuid():N}"[..12],
            peopleCount = 1,
            orderType = "DineIn"
        };
        var created = await PostAuthorizedAsync("/api/orders", payload, ownerToken);
        var orderId = GetDataId(created);

        using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/orders/{orderId}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", otherToken);
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task SameTableParticipantCanReadMergedOrder()
    {
        var firstToken = await RegisterAndGetTokenAsync();
        var secondToken = await RegisterAndGetTokenAsync();
        var table = $"T-{Guid.NewGuid():N}"[..12];
        object Payload(string requestId) => new
        {
            clientRequestId = requestId,
            orderItems = new[] { new { menuItemId = GetMenuItemId(), quantity = 1, remark = "", spiceLevel = "" } },
            remark = "",
            tableNumber = table,
            peopleCount = 2,
            orderType = "DineIn"
        };

        var first = await PostAuthorizedAsync("/api/orders", Payload($"first-{Guid.NewGuid():N}"), firstToken);
        var second = await PostAuthorizedAsync("/api/orders", Payload($"second-{Guid.NewGuid():N}"), secondToken);
        var orderId = GetDataId(first);
        Assert.Equal(orderId, GetDataId(second));

        using var request = new HttpRequestMessage(HttpMethod.Get, $"/api/orders/{orderId}");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", secondToken);
        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private int GetMenuItemId()
    {
        using var scope = _factory.Services.CreateScope();
        return scope.ServiceProvider.GetRequiredService<EasyOrderDbContext>().MenuItems.Select(x => x.Id).First();
    }

    private async Task<string> RegisterAndGetTokenAsync()
    {
        var username = $"u_{Guid.NewGuid():N}"[..20];
        var response = await _client.PostAsJsonAsync("/api/auth/register", new
        {
            username,
            password = "StrongPass123!",
            email = $"{username}@example.com",
            phone = "13800138000"
        });
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("data").GetProperty("token").GetString()!;
    }

    private async Task<string> PostAuthorizedAsync(string path, object payload, string token)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = JsonContent.Create(payload)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        var response = await _client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    private static int GetDataId(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.GetProperty("data").GetProperty("id").GetInt32();
    }
}
