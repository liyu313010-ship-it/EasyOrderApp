using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using EasyOrderBackend.Data;
using EasyOrderBackend.Models;
using EasyOrderBackend.DTOs;

namespace EasyOrderBackend.Services
{
    public interface IAuthService
    {
        Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto);
        Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto);
        Task<ApiResponse<AuthResponseDto>> WeChatLoginAsync(WeChatLoginDto dto);
    }

    public class AuthService(
        EasyOrderDbContext context,
        IConfiguration configuration,
        IHttpClientFactory httpClientFactory,
        IWebHostEnvironment environment) : IAuthService
    {
        private readonly EasyOrderDbContext _context = context;
        private readonly IConfiguration _configuration = configuration;
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
        private readonly IWebHostEnvironment _environment = environment;

        public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == dto.Username);

            if (user == null)
            {
                return ApiResponseHelper.ErrorResponse<AuthResponseDto>("用户名或密码错误");
            }

            if (!user.IsActive)
            {
                return ApiResponseHelper.ErrorResponse<AuthResponseDto>("账户已被禁用");
            }

            if (!VerifyPassword(dto.Password, user.PasswordHash))
            {
                return ApiResponseHelper.ErrorResponse<AuthResponseDto>("用户名或密码错误");
            }

            var token = GenerateJwtToken(user);

            var response = new AuthResponseDto
            {
                Token = token,
                Username = user.Username,
                AvatarUrl = user.AvatarUrl,
                UserId = user.Id,
                Role = user.Role
            };

            return ApiResponseHelper.SuccessResponse(response, "登录成功");
        }

        public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto)
        {
            var username = dto.Username.Trim();
            if (string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase))
                return ApiResponseHelper.ErrorResponse<AuthResponseDto>("该用户名不可注册");

            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);

            if (existingUser != null)
            {
                return ApiResponseHelper.ErrorResponse<AuthResponseDto>("用户名已存在");
            }

            var user = new User
            {
                Username = username,
                PasswordHash = HashPassword(dto.Password),
                Email = dto.Email,
                Phone = dto.Phone,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var token = GenerateJwtToken(user);

            var response = new AuthResponseDto
            {
                Token = token,
                Username = user.Username,
                AvatarUrl = user.AvatarUrl,
                UserId = user.Id,
                Role = user.Role
            };

            return ApiResponseHelper.SuccessResponse(response, "注册成功");
        }

        public async Task<ApiResponse<AuthResponseDto>> WeChatLoginAsync(WeChatLoginDto dto)
        {
            var openId = await GetWeChatOpenIdAsync(dto.Code);

            if (string.IsNullOrEmpty(openId))
            {
                return ApiResponseHelper.ErrorResponse<AuthResponseDto>("微信登录失败");
            }

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.OpenId == openId);

            if (user == null)
            {
                user = new User
                {
                    Username = $"wx_{openId[^8..]}",
                    PasswordHash = HashPassword(Guid.NewGuid().ToString()),
                    OpenId = openId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }

            else if (!user.IsActive)
            {
                return ApiResponseHelper.ErrorResponse<AuthResponseDto>("账户已被禁用");
            }

            var token = GenerateJwtToken(user);

            var response = new AuthResponseDto
            {
                Token = token,
                Username = user.Username,
                AvatarUrl = user.AvatarUrl,
                UserId = user.Id,
                Role = user.Role
            };

            return ApiResponseHelper.SuccessResponse(response, "微信登录成功");
        }

        private string GenerateJwtToken(User user)
        {
            var secretKey = _configuration["Jwt:SecretKey"];
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            if (string.IsNullOrWhiteSpace(secretKey))
            {
                throw new InvalidOperationException("JWT SecretKey 未配置（Jwt:SecretKey）");
            }

            if (string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience))
            {
                throw new InvalidOperationException("JWT Issuer/Audience 未配置（Jwt:Issuer / Jwt:Audience）");
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.Username),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            if (!string.IsNullOrWhiteSpace(user.Role))
            {
                claims.Add(new Claim(ClaimTypes.Role, user.Role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey ?? ""));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:ExpirationInMinutes"] ?? "1440")),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private static bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }

        private async Task<string?> GetWeChatOpenIdAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return null;
            }

            // 微信开发者工具在“游客模式”下只会返回 mock code，无法调用微信服务端换取 openid。
            // 仅在 Development 环境接受该 code，生成稳定的本地 openid；生产环境始终走微信官方接口。
            if (_environment.IsDevelopment() && code.Contains("mock", StringComparison.OrdinalIgnoreCase))
            {
                var digest = SHA256.HashData(Encoding.UTF8.GetBytes(code.Trim()));
                return $"dev_{Convert.ToHexString(digest)[..24].ToLowerInvariant()}";
            }

            var appId = _configuration["WeChat:AppId"];
            var appSecret = _configuration["WeChat:AppSecret"];
            if (string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(appSecret))
                return null;

            var client = _httpClientFactory.CreateClient("WeChat");
            var path = $"/sns/jscode2session?appid={Uri.EscapeDataString(appId)}" +
                       $"&secret={Uri.EscapeDataString(appSecret)}" +
                       $"&js_code={Uri.EscapeDataString(code)}&grant_type=authorization_code";
            using var response = await client.GetAsync(path);
            if (!response.IsSuccessStatusCode) return null;

            using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            return document.RootElement.TryGetProperty("openid", out var openId)
                ? openId.GetString()
                : null;
        }
    }
}
