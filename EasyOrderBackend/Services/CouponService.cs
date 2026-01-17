using Microsoft.EntityFrameworkCore;
using EasyOrderBackend.Data;
using EasyOrderBackend.DTOs;
using EasyOrderBackend.Models;

namespace EasyOrderBackend.Services
{
    public interface ICouponService
    {
        Task<ApiResponse<List<UserCouponDto>>> GetMyCouponsAsync(int userId);
        Task<ApiResponse<bool>> UseCouponAsync(int userId, int id);
        
        // Admin
        Task<ApiResponse<List<CouponDto>>> GetAllCouponsAsync();
        Task<ApiResponse<CouponDto>> CreateCouponAsync(CreateCouponDto dto);
        Task<ApiResponse<bool>> DeleteCouponAsync(int id);
        Task<ApiResponse<bool>> DistributeCouponAsync(int couponId);
        Task<ApiResponse<bool>> GrantCouponToUserAsync(int couponId, int userId);
    }

    public class CouponService(EasyOrderDbContext context) : ICouponService
    {
        private readonly EasyOrderDbContext _context = context;

        public async Task<ApiResponse<List<UserCouponDto>>> GetMyCouponsAsync(int userId)
        {
            var list = await _context.UserCoupons
                .Include(uc => uc.Coupon)
                .Where(uc => uc.UserId == userId)
                .OrderBy(uc => uc.IsUsed)
                .ThenByDescending(uc => uc.CreatedAt)
                .Select(uc => new UserCouponDto
                {
                    Id = uc.Id,
                    Title = uc.Coupon!.Title,
                    Amount = uc.Coupon.Amount,
                    MinSpend = uc.Coupon.MinSpend,
                    ExpireAt = uc.CreatedAt.AddDays(uc.Coupon.ExpireDays).ToLocalTime().ToString("yyyy-MM-dd"),
                    Used = uc.IsUsed
                })
                .ToListAsync();

            return ApiResponseHelper.SuccessResponse(list);
        }

        public async Task<ApiResponse<bool>> UseCouponAsync(int userId, int id)
        {
            var entity = await _context.UserCoupons.FirstOrDefaultAsync(uc => uc.Id == id && uc.UserId == userId);
            if (entity == null)
            {
                return ApiResponseHelper.ErrorResponse<bool>("优惠券不存在");
            }

            if (entity.IsUsed)
            {
                return ApiResponseHelper.SuccessResponse(true);
            }

            entity.IsUsed = true;
            entity.UsedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return ApiResponseHelper.SuccessResponse(true, "已使用");
        }

        public async Task<ApiResponse<List<CouponDto>>> GetAllCouponsAsync()
        {
            var list = await _context.Coupons
                .OrderByDescending(c => c.Id)
                .Select(c => new CouponDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Amount = c.Amount,
                    MinSpend = c.MinSpend,
                    ExpireDays = c.ExpireDays,
                    IsActive = c.IsActive
                })
                .ToListAsync();
            return ApiResponseHelper.SuccessResponse(list);
        }

        public async Task<ApiResponse<CouponDto>> CreateCouponAsync(CreateCouponDto dto)
        {
            var coupon = new Coupon
            {
                Title = dto.Title,
                Amount = dto.Amount,
                MinSpend = dto.MinSpend,
                ExpireDays = dto.ExpireDays,
                IsActive = true
            };
            _context.Coupons.Add(coupon);
            await _context.SaveChangesAsync();

            return ApiResponseHelper.SuccessResponse(new CouponDto
            {
                Id = coupon.Id,
                Title = coupon.Title,
                Amount = coupon.Amount,
                MinSpend = coupon.MinSpend,
                ExpireDays = coupon.ExpireDays,
                IsActive = coupon.IsActive
            });
        }

        public async Task<ApiResponse<bool>> DeleteCouponAsync(int id)
        {
            var coupon = await _context.Coupons.FindAsync(id);
            if (coupon == null) return ApiResponseHelper.ErrorResponse<bool>("优惠券不存在");

            // Soft delete or hard delete? Let's do hard delete but check usage
            // Usually soft delete (IsActive = false)
            // But user asked to delete.
            // Check if any user has it?
            var usedCount = await _context.UserCoupons.CountAsync(uc => uc.CouponId == id);
            if (usedCount > 0)
            {
                // Soft delete
                coupon.IsActive = false;
                await _context.SaveChangesAsync();
                return ApiResponseHelper.SuccessResponse(true, "已停用 (有关联数据)");
            }

            _context.Coupons.Remove(coupon);
            await _context.SaveChangesAsync();
            return ApiResponseHelper.SuccessResponse(true, "已删除");
        }

        public async Task<ApiResponse<bool>> DistributeCouponAsync(int couponId)
        {
            var coupon = await _context.Coupons.FindAsync(couponId);
            if (coupon == null || !coupon.IsActive) return ApiResponseHelper.ErrorResponse<bool>("优惠券不存在或已失效");

            var users = await _context.Users.Where(u => u.IsActive).ToListAsync();
            var count = 0;
            foreach (var user in users)
            {
                // Check if already has it (optional logic, maybe allow multiple?)
                // Let's assume one per user for now or just add it
                var exists = await _context.UserCoupons.AnyAsync(uc => uc.UserId == user.Id && uc.CouponId == couponId && !uc.IsUsed);
                if (!exists)
                {
                    _context.UserCoupons.Add(new UserCoupon
                    {
                        UserId = user.Id,
                        CouponId = couponId,
                        IsUsed = false,
                        CreatedAt = DateTime.UtcNow
                    });
                    count++;
                }
            }
            await _context.SaveChangesAsync();
            return ApiResponseHelper.SuccessResponse(true, $"已发放给 {count} 位用户");
        }

        public async Task<ApiResponse<bool>> GrantCouponToUserAsync(int couponId, int userId)
        {
            if (userId <= 0) return ApiResponseHelper.ErrorResponse<bool>("请输入用户ID");

            var coupon = await _context.Coupons.FindAsync(couponId);
            if (coupon == null || !coupon.IsActive) return ApiResponseHelper.ErrorResponse<bool>("优惠券不存在或已失效");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return ApiResponseHelper.ErrorResponse<bool>("用户不存在");
            if (!user.IsActive) return ApiResponseHelper.ErrorResponse<bool>("用户已被禁用");

            var exists = await _context.UserCoupons.AnyAsync(uc => uc.UserId == userId && uc.CouponId == couponId && !uc.IsUsed);
            if (exists) return ApiResponseHelper.SuccessResponse(true, "用户已拥有该优惠券");

            _context.UserCoupons.Add(new UserCoupon
            {
                UserId = userId,
                CouponId = couponId,
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            return ApiResponseHelper.SuccessResponse(true, "已发放");
        }
    }
}
