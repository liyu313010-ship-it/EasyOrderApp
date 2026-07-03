using EasyOrderBackend.Data;
using EasyOrderBackend.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace EasyOrderBackend.Tests;

public sealed class EasyOrderFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public EasyOrderFactory() => _connection.Open();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(
            new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Server=unused;Database=unused;User=unused;Password=unused",
                ["Jwt:SecretKey"] = "test-only-secret-key-that-is-longer-than-thirty-two-bytes",
                ["Jwt:Issuer"] = "EasyOrderApp",
                ["Jwt:Audience"] = "EasyOrderUsers",
                ["Jwt:ExpirationInMinutes"] = "5",
                ["Cors:AllowedOrigins:0"] = "http://localhost:8081"
            }));

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<EasyOrderDbContext>>();
            services.AddDbContext<EasyOrderDbContext>(options => options.UseSqlite(_connection));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EasyOrderDbContext>();
        if (!db.Categories.Any())
        {
            var category = new Category { Name = "测试分类", IsActive = true };
            db.Categories.Add(category);
            db.SaveChanges();
            db.MenuItems.Add(new MenuItem
            {
                Name = "测试菜品",
                Price = 12.50m,
                CategoryId = category.Id,
                IsAvailable = true
            });
            db.SaveChanges();
        }
        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection.Dispose();
    }
}
