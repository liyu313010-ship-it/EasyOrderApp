using Microsoft.EntityFrameworkCore;
using EasyOrderBackend.Data;
using EasyOrderBackend.DTOs;
using EasyOrderBackend.Models;

namespace EasyOrderBackend.Services
{
    public interface IUserService
    {
        Task<ApiResponse<List<UserDto>>> GetAllUsersAsync();
        Task<ApiResponse<UserDto>> GetUserByIdAsync(int id);
        Task<ApiResponse<bool>> UpdateUserStatusAsync(int id, bool isActive);
        Task<ApiResponse<UserDto>> UpdateProfileAsync(int userId, UpdateProfileDto dto);
        Task<ApiResponse<bool>> ResetPasswordToDefaultAsync(int id);
    }

    public class UserService(EasyOrderDbContext context) : IUserService
    {
        private readonly EasyOrderDbContext _context = context;

        public async Task<ApiResponse<List<UserDto>>> GetAllUsersAsync()
        {
            var users = await _context.Users
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Username = u.Username,
                    Email = u.Email,
                    Phone = u.Phone,
                    Role = u.Role,
                    AvatarUrl = u.AvatarUrl,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();

            return ApiResponseHelper.SuccessResponse(users);
        }

        public async Task<ApiResponse<UserDto>> GetUserByIdAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return ApiResponseHelper.ErrorResponse<UserDto>("用户不存在");

            return ApiResponseHelper.SuccessResponse(new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role,
                AvatarUrl = user.AvatarUrl,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            });
        }

        public async Task<ApiResponse<bool>> UpdateUserStatusAsync(int id, bool isActive)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return ApiResponseHelper.ErrorResponse<bool>("用户不存在");

            user.IsActive = isActive;
            await _context.SaveChangesAsync();
            return ApiResponseHelper.SuccessResponse(true, "用户状态已更新");
        }

        public async Task<ApiResponse<UserDto>> UpdateProfileAsync(int userId, UpdateProfileDto dto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return ApiResponseHelper.ErrorResponse<UserDto>("用户不存在");

            if (dto.Phone != null) user.Phone = dto.Phone;
            if (dto.Email != null) user.Email = dto.Email;
            if (dto.AvatarUrl != null) user.AvatarUrl = dto.AvatarUrl;

            await _context.SaveChangesAsync();

            var userDto = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Phone = user.Phone,
                Role = user.Role,
                AvatarUrl = user.AvatarUrl,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };

            return ApiResponseHelper.SuccessResponse(userDto, "个人资料已更新");
        }

        public async Task<ApiResponse<bool>> ResetPasswordToDefaultAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return ApiResponseHelper.ErrorResponse<bool>("用户不存在");
            if (string.Equals(user.Username, "admin", StringComparison.OrdinalIgnoreCase))
            {
                return ApiResponseHelper.ErrorResponse<bool>("不允许重置管理员密码");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword("123456");
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ApiResponseHelper.SuccessResponse(true, "密码已重置为 123456");
        }
    }
}
