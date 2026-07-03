using Microsoft.EntityFrameworkCore;
using EasyOrderBackend.Data;
using EasyOrderBackend.DTOs;
using EasyOrderBackend.Models;
using System.Security.Cryptography;

namespace EasyOrderBackend.Services
{
    public interface IUserService
    {
        Task<ApiResponse<PagedResult<UserDto>>> GetAllUsersAsync(int page, int pageSize);
        Task<ApiResponse<UserDto>> GetUserByIdAsync(int id);
        Task<ApiResponse<bool>> UpdateUserStatusAsync(int id, bool isActive);
        Task<ApiResponse<UserDto>> UpdateProfileAsync(int userId, UpdateProfileDto dto);
        Task<ApiResponse<ResetPasswordResultDto>> ResetPasswordAsync(int id);
    }

    public class UserService(EasyOrderDbContext context) : IUserService
    {
        private readonly EasyOrderDbContext _context = context;

        public async Task<ApiResponse<PagedResult<UserDto>>> GetAllUsersAsync(int page, int pageSize)
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);
            var query = _context.Users.AsNoTracking().OrderByDescending(u => u.CreatedAt);
            var total = await query.CountAsync();
            var users = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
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

            return ApiResponseHelper.SuccessResponse(new PagedResult<UserDto>
            {
                Items = users,
                Total = total,
                Page = page,
                PageSize = pageSize
            });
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
            if (user.Role == "Admin" && !isActive)
                return ApiResponseHelper.ErrorResponse<bool>("不允许禁用管理员账户");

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

        public async Task<ApiResponse<ResetPasswordResultDto>> ResetPasswordAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return ApiResponseHelper.ErrorResponse<ResetPasswordResultDto>("用户不存在");
            if (user.Role == "Admin")
            {
                return ApiResponseHelper.ErrorResponse<ResetPasswordResultDto>("不允许通过此接口重置管理员密码");
            }

            var temporaryPassword = RandomNumberGenerator.GetString(
                "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789!@$%", 14);
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(temporaryPassword);
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ApiResponseHelper.SuccessResponse(
                new ResetPasswordResultDto { TemporaryPassword = temporaryPassword },
                "临时密码已生成，请安全地交给用户");
        }
    }
}
