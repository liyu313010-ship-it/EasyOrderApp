using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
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

    public class AuthService(EasyOrderDbContext context, IConfiguration configuration) : IAuthService
    {
        private readonly EasyOrderDbContext _context = context;
        private readonly IConfiguration _configuration = configuration;

        public async Task<ApiResponse<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == dto.Username);

            if (user == null)
            {
                return ApiResponseHelper.ErrorResponse<AuthResponseDto>("用户名或密码错误");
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
                UserId = user.Id
            };

            return ApiResponseHelper.SuccessResponse(response, "登录成功");
        }

        public async Task<ApiResponse<AuthResponseDto>> RegisterAsync(RegisterDto dto)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == dto.Username);

            if (existingUser != null)
            {
                return ApiResponseHelper.ErrorResponse<AuthResponseDto>("用户名已存在");
            }

            var user = new User
            {
                Username = dto.Username,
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
                UserId = user.Id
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

            var token = GenerateJwtToken(user);

            var response = new AuthResponseDto
            {
                Token = token,
                Username = user.Username,
                AvatarUrl = user.AvatarUrl,
                UserId = user.Id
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

            if (string.Equals(user.Username, "admin", StringComparison.OrdinalIgnoreCase))
            {
                claims.Add(new Claim(ClaimTypes.Role, "Admin"));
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

        private static Task<string?> GetWeChatOpenIdAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return Task.FromResult<string?>(null);
            }

            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(code));
            var hash = Convert.ToHexString(bytes).ToLowerInvariant();
            return Task.FromResult<string?>($"wx_openid_{hash[..16]}");
        }
    }
}
