using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using EasyOrderBackend.Data;
using EasyOrderBackend.Services;
using EasyOrderBackend.Middleware;
using FluentValidation;
using FluentValidation.AspNetCore;
using System.Security.Claims;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation()
    .AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddHttpClient("WeChat", client =>
{
    client.BaseAddress = new Uri("https://api.weixin.qq.com");
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("auth", context => RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 10,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        }));
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "EasyOrder API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

if (!builder.Environment.IsEnvironment("Testing"))
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    if (string.IsNullOrWhiteSpace(connectionString))
        throw new InvalidOperationException("数据库连接未配置（ConnectionStrings:DefaultConnection）");

    builder.Services.AddDbContext<EasyOrderDbContext>(options =>
        options.UseMySql(connectionString, new MySqlServerVersion(new Version(9, 4, 0))));
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var secretKey = builder.Configuration["Jwt:SecretKey"];
    if (string.IsNullOrWhiteSpace(secretKey) || Encoding.UTF8.GetByteCount(secretKey) < 32)
    {
        throw new InvalidOperationException("JWT SecretKey 未配置或少于 32 字节（Jwt:SecretKey）");
    }

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.FromMinutes(1)
    };
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async context =>
        {
            var rawId = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(rawId, out var userId))
            {
                context.Fail("无效用户");
                return;
            }

            var db = context.HttpContext.RequestServices.GetRequiredService<EasyOrderDbContext>();
            var active = await db.Users.AsNoTracking()
                .AnyAsync(u => u.Id == userId && u.IsActive);
            if (!active) context.Fail("账户已禁用");
        }
    };
});

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        if (allowedOrigins.Length == 0)
            throw new InvalidOperationException("Cors:AllowedOrigins 至少需要配置一个前端来源");

        policy.WithOrigins(allowedOrigins)
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IChatService, ChatService>();
builder.Services.AddScoped<ICouponService, CouponService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<EasyOrderDbContext>();
    if (app.Environment.IsEnvironment("Testing"))
        context.Database.EnsureCreated();
    else
        DbInitializer.Initialize(context, builder.Configuration);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Frontend");

app.UseHttpsRedirection();

app.UseStaticFiles();

// Backward compatibility for mini-program bundles/cache created before menu images
// were moved from /static/menu/{id}.jpg to generated assets under /uploads/menu.
var legacyMenuImages = new Dictionary<int, string>
{
    [1] = "braised-pork.jpg",
    [2] = "mala-hotpot.jpg",
    [3] = "kung-pao-chicken.jpg",
    [4] = "yangzhou-fried-rice.jpg",
    [5] = "beef-noodles.jpg",
    [6] = "fried-chicken-wings.jpg",
    [7] = "french-fries.jpg",
    [8] = "bubble-milk-tea.jpg",
    [9] = "iced-lemon-tea.jpg",
    [10] = "strawberry-cake.jpg",
    [11] = "chocolate-mousse.jpg"
};

app.MapGet("/static/menu/{id:int}.jpg", (int id, IWebHostEnvironment environment) =>
{
    if (!legacyMenuImages.TryGetValue(id, out var fileName)) return Results.NotFound();
    var path = Path.Combine(environment.WebRootPath, "uploads", "menu", fileName);
    return File.Exists(path) ? Results.File(path, "image/jpeg") : Results.NotFound();
});

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();

app.Run();

public partial class Program;
