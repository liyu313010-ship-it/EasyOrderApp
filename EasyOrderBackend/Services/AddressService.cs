using Microsoft.EntityFrameworkCore;
using EasyOrderBackend.Data;
using EasyOrderBackend.DTOs;
using EasyOrderBackend.Models;

namespace EasyOrderBackend.Services
{
    public interface IAddressService
    {
        Task<ApiResponse<List<AddressDto>>> GetMyAddressesAsync(int userId);
        Task<ApiResponse<AddressDto>> CreateAddressAsync(int userId, CreateAddressDto dto);
        Task<ApiResponse<AddressDto>> UpdateAddressAsync(int userId, int id, UpdateAddressDto dto);
        Task<ApiResponse<bool>> DeleteAddressAsync(int userId, int id);
        Task<ApiResponse<bool>> SetDefaultAsync(int userId, int id);
    }

    public class AddressService(EasyOrderDbContext context) : IAddressService
    {
        private readonly EasyOrderDbContext _context = context;

        public async Task<ApiResponse<List<AddressDto>>> GetMyAddressesAsync(int userId)
        {
            var list = await _context.Addresses
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.IsDefault)
                .ThenByDescending(a => a.UpdatedAt)
                .Select(a => new AddressDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Phone = a.Phone,
                    Detail = a.Detail,
                    IsDefault = a.IsDefault
                })
                .ToListAsync();

            return ApiResponseHelper.SuccessResponse(list);
        }

        public async Task<ApiResponse<AddressDto>> CreateAddressAsync(int userId, CreateAddressDto dto)
        {
            var hasAny = await _context.Addresses.AnyAsync(a => a.UserId == userId);
            var now = DateTime.UtcNow;
            var entity = new Address
            {
                UserId = userId,
                Name = dto.Name.Trim(),
                Phone = dto.Phone.Trim(),
                Detail = dto.Detail.Trim(),
                IsDefault = dto.IsDefault || !hasAny,
                CreatedAt = now,
                UpdatedAt = now
            };

            _context.Addresses.Add(entity);
            await _context.SaveChangesAsync();

            if (entity.IsDefault)
            {
                await ClearOtherDefaultsAsync(userId, entity.Id);
            }

            return ApiResponseHelper.SuccessResponse(new AddressDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Phone = entity.Phone,
                Detail = entity.Detail,
                IsDefault = entity.IsDefault
            }, "地址已添加");
        }

        public async Task<ApiResponse<AddressDto>> UpdateAddressAsync(int userId, int id, UpdateAddressDto dto)
        {
            var entity = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
            if (entity == null)
            {
                return ApiResponseHelper.ErrorResponse<AddressDto>("地址不存在");
            }

            entity.Name = dto.Name.Trim();
            entity.Phone = dto.Phone.Trim();
            entity.Detail = dto.Detail.Trim();
            entity.IsDefault = dto.IsDefault;
            entity.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            if (entity.IsDefault)
            {
                await ClearOtherDefaultsAsync(userId, entity.Id);
            }

            return ApiResponseHelper.SuccessResponse(new AddressDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Phone = entity.Phone,
                Detail = entity.Detail,
                IsDefault = entity.IsDefault
            }, "地址已更新");
        }

        public async Task<ApiResponse<bool>> DeleteAddressAsync(int userId, int id)
        {
            var entity = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
            if (entity == null)
            {
                return ApiResponseHelper.ErrorResponse<bool>("地址不存在");
            }

            var wasDefault = entity.IsDefault;
            _context.Addresses.Remove(entity);
            await _context.SaveChangesAsync();

            if (wasDefault)
            {
                var next = await _context.Addresses
                    .Where(a => a.UserId == userId)
                    .OrderByDescending(a => a.UpdatedAt)
                    .FirstOrDefaultAsync();

                if (next != null)
                {
                    next.IsDefault = true;
                    next.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
            }

            return ApiResponseHelper.SuccessResponse(true, "地址已删除");
        }

        public async Task<ApiResponse<bool>> SetDefaultAsync(int userId, int id)
        {
            var entity = await _context.Addresses.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);
            if (entity == null)
            {
                return ApiResponseHelper.ErrorResponse<bool>("地址不存在");
            }

            entity.IsDefault = true;
            entity.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            await ClearOtherDefaultsAsync(userId, entity.Id);
            return ApiResponseHelper.SuccessResponse(true, "默认地址已更新");
        }

        private async Task ClearOtherDefaultsAsync(int userId, int keepId)
        {
            var others = await _context.Addresses
                .Where(a => a.UserId == userId && a.Id != keepId && a.IsDefault)
                .ToListAsync();

            if (others.Count == 0)
            {
                return;
            }

            var now = DateTime.UtcNow;
            foreach (var a in others)
            {
                a.IsDefault = false;
                a.UpdatedAt = now;
            }
            await _context.SaveChangesAsync();
        }
    }
}

